
undefined8 * FUN_18063f410(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  longlong lStackX_8;
  
  puVar2 = (undefined8 *)FUN_180646cd0(&lStackX_8,param_1 + 8,param_1 + 0x48,param_1 + 0x28,0);
  uVar1 = *puVar2;
  *puVar2 = 0;
  *param_2 = uVar1;
  if (lStackX_8 != 0) {
    FUN_180645480(lStackX_8 + 0x78);
    if (0xf < *(ulonglong *)(lStackX_8 + 0x40)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lStackX_8 + 0x28));
    }
    *(undefined8 *)(lStackX_8 + 0x40) = 0xf;
    *(undefined8 *)(lStackX_8 + 0x38) = 0;
    *(undefined1 *)(lStackX_8 + 0x28) = 0;
    if (0xf < *(ulonglong *)(lStackX_8 + 0x20)) {
      __3_YAXPEAX_Z(*(undefined8 *)(lStackX_8 + 8));
    }
    *(undefined8 *)(lStackX_8 + 0x20) = 0xf;
    *(undefined8 *)(lStackX_8 + 0x18) = 0;
    *(undefined1 *)(lStackX_8 + 8) = 0;
    __3_YAXPEAX_Z(lStackX_8);
  }
  return param_2;
}

