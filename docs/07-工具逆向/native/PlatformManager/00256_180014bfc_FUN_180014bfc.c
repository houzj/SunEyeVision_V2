
undefined8
FUN_180014bfc(longlong param_1,undefined8 param_2,int param_3,undefined8 param_4,int *param_5)

{
  undefined8 uVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  int iVar8;
  
  uVar1 = *(undefined8 *)(param_1 + 0x40);
  iVar2 = func_0x000180014700(uVar1);
  iVar8 = 0;
  if (0 < iVar2) {
    do {
      lVar5 = func_0x000180014748(uVar1);
      uVar6 = func_0x000180014748(iVar8 + lVar5);
      lVar7 = func_0x000180014748(uVar6);
      iVar3 = func_0x000180014700(lVar7);
      uVar6 = func_0x000180014748(lVar7);
      if ((iVar3 == param_3) && (iVar3 = FUN_180019990(param_2,uVar6,(longlong)iVar3), iVar3 == 0))
      {
        uVar4 = func_0x000180014760(lVar7);
        iVar2 = func_0x000180014700((ulonglong)uVar4 + lVar7);
        lVar5 = func_0x000180014748((ulonglong)uVar4 + lVar7);
        if (lVar5 == 0) {
          return 0xffffffff;
        }
        if (*param_5 < iVar2) {
          return 0xffffffff;
        }
        FUN_1800182c0(param_4,lVar5,(longlong)iVar2);
        *param_5 = iVar2;
        return 0;
      }
      iVar3 = func_0x000180014760(iVar8 + lVar5);
      iVar8 = iVar8 + iVar3;
    } while (iVar8 < iVar2);
  }
  return 0xffffffff;
}

