
void FUN_18008d420(ulonglong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_18008d700(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    uVar1 = *param_1;
    puVar3 = (undefined1 *)param_1[1];
    if (puVar3 != (undefined1 *)0x0) {
      *(undefined8 *)(puVar3 + 0x18) = 0xf;
      *(undefined8 *)(puVar3 + 0x10) = 0;
      *puVar3 = 0;
      FUN_180006470(puVar3,(param_2 - uVar2 & 0xffffffffffffffe0) + uVar1,0,0xffffffffffffffff);
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_18008d700(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    puVar3 = (undefined1 *)param_1[1];
    if (puVar3 != (undefined1 *)0x0) {
      *(undefined8 *)(puVar3 + 0x18) = 0xf;
      *(undefined8 *)(puVar3 + 0x10) = 0;
      *puVar3 = 0;
      FUN_180006470(puVar3,param_2,0,0xffffffffffffffff);
    }
  }
  param_1[1] = param_1[1] + 0x20;
  return;
}

