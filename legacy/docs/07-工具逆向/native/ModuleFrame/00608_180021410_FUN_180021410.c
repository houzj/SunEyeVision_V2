
bool FUN_180021410(undefined8 *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  
  plVar1 = param_1 + 4;
  lVar2 = FUN_180034da0(param_1 + 7);
  if (lVar2 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
  }
  std::basic_ios<char,std::char_traits<char>_>::clear
            ((basic_ios<char,std::char_traits<char>_> *)
             ((longlong)*(int *)(*plVar1 + 4) + 0x20 + (longlong)param_1),0,false);
  param_1[1] = *param_1;
  param_1[0x27] = 0x200;
  param_1[0x29] = 0;
  param_1[0x28] = 0;
  return param_1[0x19] == 0;
}

