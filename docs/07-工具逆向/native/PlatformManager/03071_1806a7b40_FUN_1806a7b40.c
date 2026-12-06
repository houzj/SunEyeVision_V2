
void FUN_1806a7b40(longlong param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  uVar2 = FUN_1806a82b0(param_2);
  cVar1 = _always_noconv_codecvt_base_std__QEBA_NXZ(uVar2);
  if (cVar1 != '\0') {
    *(undefined8 *)(param_1 + 0x78) = 0;
    return;
  }
  *(undefined8 *)(param_1 + 0x78) = uVar2;
                    /* WARNING: Could not recover jumptable at 0x0001806a7b89. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __Init___basic_streambuf__WU__char_traits__W_std___std__IEAAXXZ(param_1);
  return;
}

