
void FUN_180034190(ulonglong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_180036160(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    if (param_1[1] != 0) {
      FUN_18003a420(param_1[1],((longlong)(param_2 - uVar2) / 0x220) * 0x220 + *param_1);
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_180036160(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    if (param_1[1] != 0) {
      FUN_18003a420(param_1[1],param_2);
    }
  }
  param_1[1] = param_1[1] + 0x220;
  return;
}

