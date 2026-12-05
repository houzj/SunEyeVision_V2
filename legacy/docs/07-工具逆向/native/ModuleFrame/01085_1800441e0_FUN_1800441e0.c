
undefined4 FUN_1800441e0(longlong param_1,int param_2)

{
  undefined8 uVar1;
  char cVar2;
  int iVar3;
  
  if ((*(char *)(param_1 + 0x23) != '\0') && (*(longlong *)(param_1 + 0x558) != 0)) {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,2,"[%s@%d] BatchRun is running,wait",
                    "CControlDelegate::WaitSilentExecFinish",0x462);
    }
    iVar3 = FUN_1800da550(*(undefined8 *)(param_1 + 0x558),(longlong)param_2);
    if (iVar3 == 0x102) {
      cVar2 = FUN_18001dbc0(2);
      if (cVar2 != '\0') {
        uVar1 = FUN_18001db50();
        FUN_180015b40(uVar1,2,"[%s@%d] BatchRun is timeout","CControlDelegate::WaitSilentExecFinish"
                      ,0x465);
      }
      return 0;
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,2,"[%s@%d] BatchRun finish","CControlDelegate::WaitSilentExecFinish",0x468
                   );
    }
  }
  return 1;
}

