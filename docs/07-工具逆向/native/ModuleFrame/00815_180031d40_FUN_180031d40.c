
void FUN_180031d40(basic_streambuf<char,std::char_traits<char>_> *param_1,undefined8 param_2)

{
  bool bVar1;
  codecvt_base *this;
  
  this = (codecvt_base *)FUN_180037810(param_2);
  bVar1 = std::codecvt_base::always_noconv(this);
  if (bVar1) {
    *(undefined8 *)(param_1 + 0x78) = 0;
    return;
  }
  *(codecvt_base **)(param_1 + 0x78) = this;
                    /* WARNING: Could not recover jumptable at 0x000180031d89. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  std::basic_streambuf<char,std::char_traits<char>_>::_Init(param_1);
  return;
}

