
void FUN_180582fb0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  
  lVar3 = 0;
  if ((param_2 != 0) &&
     ((0x7ffffffffffffff < param_2 || (lVar3 = __2_YAPEAX_K_Z(param_2 << 5), lVar3 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  FUN_180584f80(*param_1,param_1[1],lVar3);
  puVar4 = (undefined8 *)*param_1;
  puVar1 = (undefined8 *)param_1[1];
  uVar5 = (longlong)puVar1 - (longlong)puVar4;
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
  *param_1 = lVar3;
  param_1[2] = param_2 * 0x20 + lVar3;
  param_1[1] = (uVar5 & 0xffffffffffffffe0) + lVar3;
  return;
}

