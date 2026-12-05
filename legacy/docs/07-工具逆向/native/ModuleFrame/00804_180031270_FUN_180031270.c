
void FUN_180031270(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(undefined ***)param_1 = std::basic_filebuf<char,std::char_traits<char>_>::vftable;
  if ((*(longlong *)(param_1 + 0x90) != 0) &&
     ((basic_streambuf<char,std::char_traits<char>_> *)**(longlong **)(param_1 + 0x18) ==
      param_1 + 0x80)) {
    lVar1 = *(longlong *)(param_1 + 0x68);
    uVar2 = *(undefined8 *)(param_1 + 0x70);
    **(longlong **)(param_1 + 0x18) = lVar1;
    **(longlong **)(param_1 + 0x38) = lVar1;
    **(int **)(param_1 + 0x50) = (int)uVar2 - (int)lVar1;
  }
  if (param_1[0x88] != (basic_streambuf<char,std::char_traits<char>_>)0x0) {
    FUN_180034da0(param_1);
  }
                    /* WARNING: Could not recover jumptable at 0x0001800312d2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            (param_1);
  return;
}

