
undefined8 FUN_180014a24(longlong param_1,undefined8 param_2,uint param_3)

{
  uint uVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  
  uVar1 = func_0x000180014760(param_2);
  if (uVar1 <= param_3) {
    FUN_1800178b0(param_1,0,0x88);
    uVar3 = func_0x000180746094(param_3);
    *(undefined8 *)(param_1 + 0x80) = uVar3;
    FUN_1800182c0(uVar3,param_2,param_3);
    lVar4 = func_0x000180014748(*(undefined8 *)(param_1 + 0x80));
    uVar1 = func_0x000180014760(lVar4);
    lVar5 = lVar4 + (ulonglong)uVar1;
    iVar2 = FUN_1800148dc(param_1,lVar4);
    if (iVar2 == 0) {
      uVar1 = func_0x000180014760(lVar5);
      FUN_180014878(param_1 + 0x68,lVar5);
      *(ulonglong *)(param_1 + 0x78) = lVar5 + (ulonglong)uVar1;
      return 0;
    }
    func_0x00018074608e(*(undefined8 *)(param_1 + 0x80));
  }
  return 0xffffffff;
}

