
undefined4
FUN_180022c10(undefined8 *param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined1 uVar3;
  
  lVar2 = FUN_180025a30();
  if (lVar2 == 0) {
    return 0xfffffffc;
  }
  uVar1 = *(undefined4 *)(*(longlong *)(lVar2 + 8) + 0x74);
  if (*(int *)(*(longlong *)(lVar2 + 8) + 0x78) < 0x1000) {
    uVar3 = 0;
    if (param_4 < 0x1000) goto LAB_180022ca4;
    uVar1 = FUN_180023a60(param_1,0,0,uVar1,0);
    uVar3 = 1;
  }
  else {
    uVar3 = 1;
    if (0xfff < param_4) goto LAB_180022ca4;
    uVar1 = FUN_180023a60(param_1,0,0,uVar1,1);
    uVar3 = 0;
  }
  *(undefined4 *)(*(longlong *)(lVar2 + 8) + 0x74) = uVar1;
  uVar1 = *(undefined4 *)(*(longlong *)(lVar2 + 8) + 0x74);
LAB_180022ca4:
  uVar1 = FUN_180023a60(param_1,param_3,param_4,uVar1,uVar3);
  *(undefined4 *)(*(longlong *)(lVar2 + 8) + 0x74) = uVar1;
  *(int *)(*(longlong *)(lVar2 + 8) + 0x78) = (int)param_4;
  FUN_180021bf0(param_1 + 0x2d,*param_1);
  FUN_180021560(param_1 + 3,0,*param_1);
  FUN_180023650(param_1);
  FUN_1800256e0(param_1);
  return 1;
}

