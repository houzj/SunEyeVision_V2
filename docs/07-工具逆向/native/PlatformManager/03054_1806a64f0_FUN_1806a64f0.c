
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a64f0(undefined8 param_1)

{
  longlong lVar1;
  undefined1 auStack_188 [48];
  undefined8 uStack_158;
  int iStack_14c;
  longlong alStack_148 [2];
  undefined1 auStack_138 [8];
  undefined1 auStack_130 [136];
  longlong lStack_a8;
  undefined1 auStack_98 [96];
  undefined1 uStack_38;
  undefined8 uStack_28;
  undefined8 uStack_20;
  ulonglong uStack_18;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  FUN_1806a6f30(alStack_148);
  uStack_20 = 0xf;
  uStack_28 = 0;
  uStack_38 = 0;
  if (lStack_a8 == 0) {
    *(undefined **)((longlong)alStack_148 + (longlong)*(int *)(alStack_148[0] + 4)) = &UNK_1807ebe38
    ;
    *(int *)((longlong)&iStack_14c + (longlong)*(int *)(alStack_148[0] + 4)) =
         *(int *)(alStack_148[0] + 4) + -0xb0;
    FUN_1806a7050(auStack_138);
    __1__basic_istream__WU__char_traits__W_std___std__UEAA_XZ(auStack_130);
    __1__basic_ios__WU__char_traits__W_std___std__UEAA_XZ(auStack_98);
  }
  else {
    FUN_1806a66c0(param_1,alStack_148);
    lVar1 = FUN_1806a7ec0(auStack_138);
    if (lVar1 == 0) {
      _setstate___basic_ios__WU__char_traits__W_std___std__QEAAXH_N_Z
                ((longlong)alStack_148 + (longlong)*(int *)(alStack_148[0] + 4),2);
    }
    *(undefined **)((longlong)alStack_148 + (longlong)*(int *)(alStack_148[0] + 4)) = &UNK_1807ebe38
    ;
    *(int *)((longlong)&iStack_14c + (longlong)*(int *)(alStack_148[0] + 4)) =
         *(int *)(alStack_148[0] + 4) + -0xb0;
    FUN_1806a7050(auStack_138);
    __1__basic_istream__WU__char_traits__W_std___std__UEAA_XZ(auStack_130);
    __1__basic_ios__WU__char_traits__W_std___std__UEAA_XZ(auStack_98);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_188);
  return;
}

