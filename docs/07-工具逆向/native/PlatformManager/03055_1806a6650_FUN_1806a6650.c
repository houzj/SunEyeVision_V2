
void FUN_1806a6650(longlong *param_1)

{
  longlong *plVar1;
  
  plVar1 = param_1 + 0x16;
  *(undefined **)((longlong)*(int *)(*param_1 + 4) + -0xb0 + (longlong)plVar1) = &UNK_1807ebe38;
  *(int *)((longlong)*(int *)(*param_1 + 4) + -0xb4 + (longlong)plVar1) =
       *(int *)(*param_1 + 4) + -0xb0;
  FUN_1806a7050(param_1 + 2);
  __1__basic_istream__WU__char_traits__W_std___std__UEAA_XZ(param_1 + 3);
                    /* WARNING: Could not recover jumptable at 0x0001806a66ae. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __1__basic_ios__WU__char_traits__W_std___std__UEAA_XZ(plVar1);
  return;
}

