
undefined8 FUN_180085240(longlong param_1,int param_2,int param_3)

{
  int *piVar1;
  uint uVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  
  lVar5 = (longlong)param_2;
  uVar2 = *(uint *)(param_1 + 0x10 + lVar5 * 0xc);
  iVar4 = ((param_3 + 3U & 0xfffffffc) + *(int *)(param_1 + 4 + lVar5 * 0xc)) - uVar2;
  lVar3 = param_1 + (ulonglong)uVar2;
  if (iVar4 != 0) {
    func_0x000180085108(param_1,0xffffffff);
    func_0x000180745b80(iVar4 + lVar3,lVar3);
    param_2 = param_2 + 1;
    for (lVar3 = (longlong)param_2; piVar1 = (int *)(param_1 + lVar3 * 0xc), *piVar1 != -1;
        lVar3 = lVar3 + 1) {
      piVar1 = piVar1 + 1;
      *piVar1 = *piVar1 + iVar4;
      param_2 = param_2 + 1;
    }
    piVar1 = (int *)(param_1 + 4 + (longlong)param_2 * 0xc);
    *piVar1 = *piVar1 + iVar4;
    *(int *)(param_1 + 8 + lVar5 * 0xc) = param_3;
  }
  return 0;
}

