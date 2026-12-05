
void FUN_180646220(longlong *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  code *pcVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong lVar6;
  ulonglong uVar7;
  longlong lVar8;
  
  if (param_1[2] - param_1[1] >> 3 != 0) {
    return;
  }
  lVar6 = param_1[1] - *param_1 >> 3;
  if (lVar6 != 0x1fffffffffffffff) {
    uVar7 = lVar6 + 1;
    uVar4 = param_1[2] - *param_1 >> 3;
    if (0x1fffffffffffffff - (uVar4 >> 1) < uVar4) {
      uVar4 = 0;
      if (uVar7 != 0) {
        uVar4 = uVar7;
      }
    }
    else {
      uVar4 = uVar4 + (uVar4 >> 1);
      if (uVar4 < uVar7) {
        uVar4 = uVar7;
      }
    }
    lVar6 = 0;
    if ((uVar4 != 0) &&
       ((0x1fffffffffffffff < uVar4 || (lVar6 = __2_YAPEAX_K_Z(uVar4 * 8), lVar6 == 0)))) {
      __Xbad_alloc_std__YAXXZ();
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    func_0x00018064b0a0(*param_1,param_1[1],lVar6);
    plVar5 = (longlong *)*param_1;
    plVar1 = (longlong *)param_1[1];
    lVar8 = (longlong)plVar1 - (longlong)plVar5;
    if (plVar5 != (longlong *)0x0) {
      for (; plVar5 != plVar1; plVar5 = plVar5 + 1) {
        puVar2 = (undefined8 *)*plVar5;
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1);
        }
      }
      __3_YAXPEAX_Z(*param_1);
    }
    param_1[2] = lVar6 + uVar4 * 8;
    param_1[1] = lVar6 + (lVar8 >> 3) * 8;
    *param_1 = lVar6;
    return;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
  pcVar3 = (code *)swi(3);
  (*pcVar3)();
  return;
}

