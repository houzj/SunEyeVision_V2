
undefined8 FUN_180022860(longlong param_1,short *param_2)

{
  longlong *plVar1;
  undefined1 auVar2 [16];
  __uint64 _Var3;
  void *_Dst;
  longlong lVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  
  plVar1 = (longlong *)(param_1 + 0x3b0);
  FUN_1800320d0(param_1 + 0x3d0,plVar1);
  if ((*param_2 != DAT_18021da38) || (param_2[1] != DAT_18021da3a)) {
    if ((*param_2 != DAT_18021da3c) ||
       ((param_2[1] != DAT_18021da3e || (param_2[2] != DAT_18021da40)))) {
      if ((*param_2 == DAT_18021da10) && (param_2[1] == DAT_18021da12)) {
        *plVar1 = *(longlong *)(param_1 + 0x3a8);
        *(longlong *)(param_1 + 0x3d8) = *(longlong *)(param_1 + 0x3d8) + -8;
        return 1;
      }
      uVar6 = 0;
      uVar7 = 0xffffffffffffffff;
      do {
        uVar7 = uVar7 + 1;
      } while (param_2[uVar7] != 0);
      uVar8 = uVar6;
      if ((uVar7 != 0) && (*param_2 == 0x5c)) {
        *plVar1 = *(longlong *)(param_1 + 0x3a8);
        uVar6 = 1;
        uVar8 = uVar6;
      }
      while( true ) {
        for (; (uVar6 < uVar7 && (param_2[uVar6] != 0x5c)); uVar6 = uVar6 + 1) {
        }
        auVar2._8_8_ = 0;
        auVar2._0_8_ = (uVar6 - uVar8) + 1;
        _Var3 = SUB168(ZEXT816(2) * auVar2,0);
        if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
          _Var3 = 0xffffffffffffffff;
        }
        _Dst = operator_new(_Var3);
        memmove(_Dst,param_2 + uVar8,
                ((longlong)((uVar6 * 2 - (longlong)(param_2 + uVar8)) + (longlong)param_2) >> 1) * 2
               );
        *(undefined2 *)((longlong)_Dst + (uVar6 - uVar8) * 2) = 0;
        lVar4 = FUN_180025b50();
        *plVar1 = lVar4;
        operator_delete__(_Dst);
        uVar6 = uVar6 + 1;
        if (*plVar1 == 0) break;
        uVar8 = uVar6;
        if (uVar7 <= uVar6) {
          uVar5 = 1;
LAB_180022a3f:
          *(longlong *)(param_1 + 0x3d8) = *(longlong *)(param_1 + 0x3d8) + -8;
          return uVar5;
        }
      }
      uVar5 = 0xfffffffe;
      *plVar1 = *(longlong *)(*(longlong *)(param_1 + 0x3d8) + -8);
      goto LAB_180022a3f;
    }
    if (*(longlong *)*plVar1 != 0) {
      *plVar1 = *(longlong *)*plVar1;
    }
  }
  *(longlong *)(param_1 + 0x3d8) = *(longlong *)(param_1 + 0x3d8) + -8;
  return 1;
}

