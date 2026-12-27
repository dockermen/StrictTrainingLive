import json, subprocess, pathlib, base64, sys
GH="/home/hatch/workspace/custom-connectors/custom.github-pat/bin/gh_api.py"
root=pathlib.Path.home()/"workspace/your_files/StrictTrainingLive"
files=sys.argv[2:]
def api(method,path,data=None):
    cmd=["python3",GH,method,path]
    if data is not None:
        tf="/tmp/gh_payload.json"; pathlib.Path(tf).write_text(json.dumps(data))
        cmd+=["--data-file",tf]
    r=subprocess.run(cmd,capture_output=True,text=True)
    if r.returncode: print(r.stderr); sys.exit(1)
    return json.loads(r.stdout)
ref=api("GET","/repos/dockermen/StrictTrainingLive/git/ref/heads/main")
base=ref["object"]["sha"]
commit=api("GET",f"/repos/dockermen/StrictTrainingLive/git/commits/{base}")
tree_items=[]
for rel in files:
    blob=api("POST","/repos/dockermen/StrictTrainingLive/git/blobs",
             {"content":base64.b64encode((root/rel).read_bytes()).decode(),"encoding":"base64"})
    tree_items.append({"path":rel,"mode":"100644","type":"blob","sha":blob["sha"]})
    print("blob",rel)
tree=api("POST","/repos/dockermen/StrictTrainingLive/git/trees",
         {"base_tree":commit["tree"]["sha"],"tree":tree_items})
new=api("POST","/repos/dockermen/StrictTrainingLive/git/commits",
        {"message":sys.argv[1],"tree":tree["sha"],"parents":[base]})
api("PATCH","/repos/dockermen/StrictTrainingLive/git/refs/heads/main",{"sha":new["sha"]})
print("commit",new["sha"][:7])
