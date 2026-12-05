
undefined8 FUN_18064b600(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  uVar2 = 0;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    if (0xfffffffffffffff < param_2) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
      pcVar1 = (code *)swi(3);
      uVar2 = (*pcVar1)();
      return uVar2;
    }
    lVar3 = __2_YAPEAX_K_Z(param_2 * 0x10);
    if (lVar3 == 0) {
      __Xbad_alloc_std__YAXXZ();
      pcVar1 = (code *)swi(3);
      uVar2 = (*pcVar1)();
      return uVar2;
    }
    *param_1 = lVar3;
    param_1[1] = lVar3;
    lVar3 = lVar3 + param_2 * 0x10;
    param_1[2] = lVar3;
    uVar2 = CONCAT71((int7)((ulonglong)lVar3 >> 8),1);
  }
  return uVar2;
}

