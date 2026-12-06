
void FUN_18058ff40(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined1 auStackX_10 [8];
  
  if (param_2 <= (ulonglong)(param_1[2] - param_1[1] >> 5)) {
    return;
  }
  lVar6 = param_1[1] - *param_1 >> 5;
  if (0x7ffffffffffffffU - lVar6 < param_2) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  param_2 = lVar6 + param_2;
  uVar3 = param_1[2] - *param_1 >> 5;
  if (0x7ffffffffffffff - (uVar3 >> 1) < uVar3) {
    uVar3 = 0;
    if (param_2 != 0) {
      uVar3 = param_2;
    }
  }
  else {
    uVar3 = uVar3 + (uVar3 >> 1);
    if (uVar3 < param_2) {
      uVar3 = param_2;
    }
  }
  lVar6 = 0;
  if ((uVar3 != 0) &&
     ((0x7ffffffffffffff < uVar3 || (lVar6 = __2_YAPEAX_K_Z(uVar3 << 5), lVar6 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  FUN_180590110(*param_1,param_1[1],lVar6,auStackX_10,0,auStackX_10[0]);
  puVar4 = (undefined8 *)*param_1;
  puVar1 = (undefined8 *)param_1[1];
  uVar5 = (longlong)puVar1 - (longlong)puVar4;
  if (puVar4 != (undefined8 *)0x0) {
    for (; puVar4 != puVar1; puVar4 = puVar4 + 4) {
      if (0xf < (ulonglong)puVar4[3]) {
        __3_YAXPEAX_Z(*puVar4);
      }
      puVar4[3] = 0xf;
      puVar4[2] = 0;
      *(undefined1 *)puVar4 = 0;
    }
    __3_YAXPEAX_Z(*param_1);
  }
  *param_1 = lVar6;
  param_1[2] = uVar3 * 0x20 + lVar6;
  param_1[1] = (uVar5 & 0xffffffffffffffe0) + lVar6;
  return;
}

