
void FUN_1800e85b0(ulonglong *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_1800e8660(param_1);
    }
    param_2 = (param_2 - uVar2 & 0xffffffffffffffc0) + *param_1;
  }
  else if (uVar1 == param_1[2]) {
    FUN_1800e8660(param_1);
  }
  puVar3 = (undefined1 *)param_1[1];
  if (puVar3 != (undefined1 *)0x0) {
    *(undefined8 *)(puVar3 + 0x18) = 0xf;
    *(undefined8 *)(puVar3 + 0x10) = 0;
    *puVar3 = 0;
    FUN_18001f540(puVar3,param_2);
    *(undefined8 *)(puVar3 + 0x38) = 0xf;
    *(undefined8 *)(puVar3 + 0x30) = 0;
    puVar3[0x20] = 0;
    FUN_18001f540(puVar3 + 0x20,param_2 + 0x20);
  }
  param_1[1] = param_1[1] + 0x40;
  return;
}

