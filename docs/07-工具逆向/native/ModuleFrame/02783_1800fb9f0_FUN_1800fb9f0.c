
bool FUN_1800fb9f0(longlong param_1,undefined4 param_2,char param_3)

{
  char cVar1;
  undefined8 uVar2;
  char *pcVar3;
  bool bVar4;
  
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    pcVar3 = "false";
    if (param_3 != '\0') {
      pcVar3 = "true";
    }
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,1,"[%s@%d] Initilize thread pool, thread num=%d, priority is %s",
                  "CConcurrentThreadPoolImpl::Init",0x1f,param_2,pcVar3);
  }
  *(char *)(param_1 + 0x48) = param_3;
  FUN_1801e8660(param_1 + 0x18,0,0);
  if (*(longlong *)(param_1 + 0x18) == 0) {
    bVar4 = false;
  }
  else {
    cVar1 = FUN_1800fbab0(param_1,param_2);
    bVar4 = cVar1 != '\0';
  }
  return bVar4;
}

