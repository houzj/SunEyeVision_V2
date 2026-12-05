
void FUN_18063db50(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  int iVar1;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,2,param_1 + 8,param_4,0xfffffffffffffffe);
  iVar1 = *(int *)(param_3 + 8);
  if (0xc < iVar1) {
    iVar1 = iVar1 + -0xc;
  }
  FUN_180646830(iVar1,param_4);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

