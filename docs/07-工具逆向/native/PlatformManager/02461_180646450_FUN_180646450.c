
void FUN_180646450(longlong *param_1,ulonglong param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  code *pcVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  
  lVar4 = 0;
  if ((param_2 != 0) &&
     ((0x1fffffffffffffff < param_2 || (lVar4 = __2_YAPEAX_K_Z(param_2 * 8), lVar4 == 0)))) {
    __Xbad_alloc_std__YAXXZ();
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  func_0x00018064b0a0(*param_1,param_1[1],lVar4);
  plVar5 = (longlong *)*param_1;
  plVar1 = (longlong *)param_1[1];
  lVar6 = (longlong)plVar1 - (longlong)plVar5;
  if (plVar5 != (longlong *)0x0) {
    for (; plVar5 != plVar1; plVar5 = plVar5 + 1) {
      puVar2 = (undefined8 *)*plVar5;
      if (puVar2 != (undefined8 *)0x0) {
        (**(code **)*puVar2)(puVar2,1);
      }
    }
    __3_YAXPEAX_Z(*param_1);
  }
  param_1[2] = lVar4 + param_2 * 8;
  param_1[1] = lVar4 + (lVar6 >> 3) * 8;
  *param_1 = lVar4;
  return;
}

