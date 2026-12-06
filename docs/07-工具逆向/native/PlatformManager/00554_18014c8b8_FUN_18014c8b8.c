
void FUN_18014c8b8(longlong param_1,longlong param_2,longlong param_3)

{
  undefined4 uVar1;
  undefined8 uVar2;
  uint uVar3;
  byte bStackX_10;
  
  if (param_3 == param_2 + 0x98) {
    bStackX_10 = *(byte *)(param_2 + 0x13a);
    *(undefined1 *)(param_2 + 0x138) = 0;
  }
  else if (param_3 == param_2 + 0xe8) {
    bStackX_10 = *(byte *)(param_2 + 0x13b);
    *(undefined1 *)(param_2 + 0x139) = 0;
  }
  if (*(int *)(param_3 + 0x20) < 0) {
    if (*(char *)(param_2 + 0x13c) == '\0') goto code_r0x00018014c954;
    *(undefined1 *)(param_2 + 0x13c) = 0;
    uVar1 = func_0x000180152d20(*(undefined4 *)(param_3 + 0x20));
    FUN_180148494(param_1,uVar1);
    uVar3 = 0;
    uVar2 = 0xffffffff;
  }
  else {
    uVar3 = *(uint *)(param_3 + 0x28) & ~(uint)bStackX_10 & (uint)*(byte *)(param_2 + 0x13c);
    if (uVar3 == 0) goto code_r0x00018014c954;
    uVar2 = 0;
  }
  (**(code **)(param_2 + 0x40))(param_2,uVar2,uVar3);
code_r0x00018014c954:
  if ((*(byte *)(param_2 + 0x13c) & ~(*(byte *)(param_2 + 0x138) | *(byte *)(param_2 + 0x139))) == 0
     ) {
    uVar3 = *(uint *)(param_2 + 0x38);
    if (((((uVar3 & 1) != 0) && (*(byte *)(param_2 + 0x138) == 0)) &&
        (*(byte *)(param_2 + 0x139) == 0)) && ((uVar3 & 4) == 0)) {
      *(uint *)(param_2 + 0x38) = uVar3 | 4;
      *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
      *(longlong *)(param_1 + 0x58) = param_2;
    }
  }
  else {
    FUN_18014c7dc(param_1,param_2);
  }
  return;
}

