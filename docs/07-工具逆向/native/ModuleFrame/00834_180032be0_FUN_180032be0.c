
void FUN_180032be0(ulonglong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong lVar3;
  
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_180035710(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    lVar3 = ((longlong)(param_2 - uVar2) / 0x38) * 0x38 + *param_1;
    uVar1 = param_1[1];
    if (uVar1 != 0) {
      FUN_180032590(uVar1,lVar3);
      FUN_180030e60(uVar1 + 0x18,lVar3 + 0x18);
      *(undefined1 *)(uVar1 + 0x30) = *(undefined1 *)(lVar3 + 0x30);
      *(undefined2 *)(uVar1 + 0x32) = *(undefined2 *)(lVar3 + 0x32);
      *(undefined4 *)(uVar1 + 0x34) = *(undefined4 *)(lVar3 + 0x34);
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_180035710(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    uVar1 = param_1[1];
    if (uVar1 != 0) {
      FUN_180032590(uVar1,param_2);
      FUN_180030e60(uVar1 + 0x18,param_2 + 0x18);
      *(undefined1 *)(uVar1 + 0x30) = *(undefined1 *)(param_2 + 0x30);
      *(undefined2 *)(uVar1 + 0x32) = *(undefined2 *)(param_2 + 0x32);
      *(undefined4 *)(uVar1 + 0x34) = *(undefined4 *)(param_2 + 0x34);
    }
  }
  param_1[1] = param_1[1] + 0x38;
  return;
}

