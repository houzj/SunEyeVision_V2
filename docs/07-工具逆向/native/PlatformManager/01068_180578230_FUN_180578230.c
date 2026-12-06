
void FUN_180578230(undefined8 *param_1,ulonglong param_2,longlong param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  uVar5 = param_2 | 0xf;
  if (uVar5 != 0xffffffffffffffff) {
    uVar1 = param_1[3];
    uVar3 = uVar1 >> 1;
    param_2 = uVar5;
    if ((uVar5 / 3 < uVar3) && (param_2 = 0xfffffffffffffffe, uVar1 <= -uVar3 - 2)) {
      param_2 = uVar3 + uVar1;
    }
  }
  puVar2 = (undefined8 *)0x0;
  if ((param_2 != 0xffffffffffffffff) &&
     (puVar2 = (undefined8 *)__2_YAPEAX_K_Z(), puVar2 == (undefined8 *)0x0)) {
    __Xbad_alloc_std__YAXXZ();
  }
  if (param_3 != 0) {
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      func_0x000180746604(puVar2,puVar4,param_3,param_4,uVar6);
    }
  }
  if (0xf < (ulonglong)param_1[3]) {
    __3_YAXPEAX_Z(*param_1);
  }
  *(undefined1 *)param_1 = 0;
  *param_1 = puVar2;
  param_1[3] = param_2;
  param_1[2] = param_3;
  if (0xf < param_2) {
    param_1 = puVar2;
  }
  *(undefined1 *)((longlong)param_1 + param_3) = 0;
  return;
}

