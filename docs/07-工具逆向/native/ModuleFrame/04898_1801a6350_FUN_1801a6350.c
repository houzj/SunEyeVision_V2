
undefined8
FUN_1801a6350(longlong *param_1,
             basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_2,uint param_3)

{
  char cVar1;
  int iVar2;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *pbVar3;
  longlong *plVar4;
  __uint64 _Var5;
  
  _Var5 = (__uint64)(int)param_3;
  if (*(longlong *)(param_2 + 0x10) != 0) {
    *(undefined8 *)(param_2 + 0x10) = 0;
    pbVar3 = param_2;
    if (0xf < *(ulonglong *)(param_2 + 0x18)) {
      pbVar3 = *(basic_string<char,std::char_traits<char>,std::allocator<char>_> **)param_2;
    }
    *pbVar3 = (basic_string<char,std::char_traits<char>,std::allocator<char>_>)0x0;
  }
  plVar4 = param_1 + 5;
  if ((int)param_1[6] < (int)param_1[5]) {
    plVar4 = param_1 + 6;
  }
  if (((((int)*plVar4 != 0x7fffffff) &&
       (iVar2 = (((*(int *)((longlong)param_1 + 0x2c) - (int)param_1[3]) + (int)param_1[1]) -
                (int)*param_1) + (int)*plVar4, 0 < iVar2)) && (0 < (int)param_3)) &&
     ((int)param_3 <= iVar2)) {
    std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::reserve(param_2,_Var5);
  }
  iVar2 = (int)param_1[1] - (int)*param_1;
  if (iVar2 < (int)param_3) {
    do {
      if (iVar2 != 0) {
        FUN_18001f5e0(param_2,*param_1,(longlong)iVar2);
      }
      param_3 = (int)_Var5 - iVar2;
      _Var5 = (__uint64)param_3;
      *param_1 = *param_1 + (longlong)iVar2;
      cVar1 = FUN_1801a6d00(param_1);
      if (cVar1 == '\0') {
        return 0;
      }
      iVar2 = (int)param_1[1] - (int)*param_1;
    } while (iVar2 < (int)param_3);
  }
  FUN_18001f5e0(param_2,*param_1,(longlong)(int)param_3);
  *param_1 = *param_1 + (longlong)(int)param_3;
  return 1;
}

