
longlong * FUN_180646520(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    if (0xf0f0f0f0f0f0f0 < param_2) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
      pcVar1 = (code *)swi(3);
      plVar2 = (longlong *)(*pcVar1)();
      return plVar2;
    }
    lVar4 = param_2 * 0x110;
    lVar3 = __2_YAPEAX_K_Z(lVar4);
    if (lVar3 == 0) {
      __Xbad_alloc_std__YAXXZ();
      pcVar1 = (code *)swi(3);
      plVar2 = (longlong *)(*pcVar1)();
      return plVar2;
    }
    *param_1 = lVar3;
    param_1[2] = lVar4 + lVar3;
    param_1[1] = lVar3;
    func_0x0001806497f0(lVar3,param_2);
    param_1[1] = param_1[1] + lVar4;
  }
  return param_1;
}

