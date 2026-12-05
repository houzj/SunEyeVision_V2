
void FUN_1805829b0(longlong *param_1)

{
  undefined8 *puVar1;
  code *pcVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  
  if (param_1[2] - param_1[1] >> 5 != 0) {
    return;
  }
  lVar5 = param_1[1] - *param_1 >> 5;
  if (lVar5 == 0x7ffffffffffffff) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar6 = lVar5 + 1;
  uVar3 = param_1[2] - *param_1 >> 5;
  if (0x7ffffffffffffff - (uVar3 >> 1) < uVar3) {
    uVar3 = 0;
    if (uVar6 != 0) {
      uVar3 = uVar6;
    }
  }
  else {
    uVar3 = uVar3 + (uVar3 >> 1);
    if (uVar3 < uVar6) {
      uVar3 = uVar6;
    }
  }
  lVar5 = 0;
  if ((uVar3 != 0) &&
     ((0x7ffffffffffffff < uVar3 || (lVar5 = __2_YAPEAX_K_Z(uVar3 << 5), lVar5 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  FUN_180584f80(*param_1,param_1[1],lVar5);
  puVar4 = (undefined8 *)*param_1;
  puVar1 = (undefined8 *)param_1[1];
  uVar6 = (longlong)puVar1 - (longlong)puVar4;
  if (puVar4 != (undefined8 *)0x0) {
    for (; puVar4 != puVar1; puVar4 = puVar4 + 4) {
      if (7 < (ulonglong)puVar4[3]) {
        __3_YAXPEAX_Z(*puVar4);
      }
      puVar4[3] = 7;
      puVar4[2] = 0;
      *(undefined2 *)puVar4 = 0;
    }
    __3_YAXPEAX_Z(*param_1);
  }
  *param_1 = lVar5;
  param_1[2] = uVar3 * 0x20 + lVar5;
  param_1[1] = (uVar6 & 0xffffffffffffffe0) + lVar5;
  return;
}

