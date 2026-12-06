
undefined * Catch_All_1801eebc8(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    plVar3 = *(longlong **)(param_2 + 0xa0);
    if (0xf < (ulonglong)plVar3[3]) {
      plVar3 = (longlong *)*plVar3;
    }
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] %s Allocate memory failed, policydata=%d",
                  "CControlDelegate::SaveRunningPolicyToMem",0x1741,plVar3,
                  *(undefined4 *)(param_2 + 0x4c));
  }
  *(undefined4 *)(param_2 + 0x40) = 0xe0000003;
  return &DAT_18005fe71;
}

