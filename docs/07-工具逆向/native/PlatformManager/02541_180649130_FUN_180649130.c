
void FUN_180649130(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 auStackX_8 [2];
  longlong alStackX_18 [2];
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)FUN_180649c30(alStackX_18);
  auStackX_8[0] = *puVar1;
  *puVar1 = 0;
  (**(code **)(*param_1 + 0x40))(param_1,auStackX_8,param_3,param_4,uVar2);
  if (alStackX_18[0] != 0) {
    FUN_180645480(alStackX_18[0] + 0x78);
    if (0xf < *(ulonglong *)(alStackX_18[0] + 0x40)) {
      __3_YAXPEAX_Z(*(undefined8 *)(alStackX_18[0] + 0x28));
    }
    *(undefined8 *)(alStackX_18[0] + 0x40) = 0xf;
    *(undefined8 *)(alStackX_18[0] + 0x38) = 0;
    *(undefined1 *)(alStackX_18[0] + 0x28) = 0;
    if (0xf < *(ulonglong *)(alStackX_18[0] + 0x20)) {
      __3_YAXPEAX_Z(*(undefined8 *)(alStackX_18[0] + 8));
    }
    *(undefined8 *)(alStackX_18[0] + 0x20) = 0xf;
    *(undefined8 *)(alStackX_18[0] + 0x18) = 0;
    *(undefined1 *)(alStackX_18[0] + 8) = 0;
    __3_YAXPEAX_Z(alStackX_18[0]);
  }
  return;
}

