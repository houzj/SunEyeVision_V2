
void FUN_180081890(ulonglong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (*param_1 <= param_2)) {
    lVar2 = param_2 - *param_1;
    lVar2 = lVar2 / 6 + (lVar2 >> 0x3f);
    if (uVar1 == param_1[2]) {
      FUN_180081d40(param_1);
    }
    if (param_1[1] != 0) {
      FUN_180082750(param_1[1],((lVar2 >> 3) - (lVar2 >> 0x3f)) * 0x30 + *param_1,param_3,param_4,
                    uVar3);
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_180081d40(param_1);
    }
    if (param_1[1] != 0) {
      FUN_180082750(param_1[1],param_2,param_3,param_4,uVar3);
    }
  }
  param_1[1] = param_1[1] + 0x30;
  return;
}

