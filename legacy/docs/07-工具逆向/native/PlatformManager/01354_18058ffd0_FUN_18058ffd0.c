
void FUN_18058ffd0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined1 auStackX_10 [8];
  
  lVar3 = 0;
  if ((param_2 != 0) &&
     ((0x7ffffffffffffff < param_2 || (lVar3 = __2_YAPEAX_K_Z(param_2 << 5), lVar3 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  FUN_180590110(*param_1,param_1[1],lVar3,auStackX_10,0,auStackX_10[0]);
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
  *param_1 = lVar3;
  param_1[2] = param_2 * 0x20 + lVar3;
  param_1[1] = (uVar5 & 0xffffffffffffffe0) + lVar3;
  return;
}

