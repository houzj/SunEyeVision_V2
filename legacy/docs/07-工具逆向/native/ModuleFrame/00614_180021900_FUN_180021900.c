
undefined8 FUN_180021900(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  char *pcVar2;
  ulonglong *puVar3;
  longlong lVar4;
  __uint64 _Var5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  uint uStack_54;
  undefined8 local_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  longlong local_38;
  
  uVar9 = param_2[1] - *param_2 >> 3;
  _Var5 = *(longlong *)(param_1 + 0x148) - *(longlong *)(param_1 + 0x138) * uVar9;
  *(__uint64 *)(param_1 + 0x148) = _Var5;
  if (_Var5 != 0) {
    pcVar2 = operator_new(_Var5);
    uVar10 = 0;
    uVar7 = uVar10;
    uVar8 = uVar10;
    if (*(longlong *)(param_1 + 0x140) != 0) {
      do {
        local_38 = (ulonglong)uStack_54 << 0x20;
        local_48 = *(longlong *)(param_1 + 0x138) * uVar7;
        uStack_40 = 0;
        uStack_3c = 0;
        std::basic_istream<char,std::char_traits<char>_>::seekg
                  ((basic_istream<char,std::char_traits<char>_> *)(param_1 + 0x20),&local_48);
        if (uVar9 != 0) {
          puVar3 = (ulonglong *)*param_2;
          uVar6 = uVar10;
          do {
            if (uVar7 == *puVar3) goto LAB_1800219ff;
            uVar6 = uVar6 + 1;
            puVar3 = puVar3 + 1;
          } while (uVar6 < uVar9);
        }
        std::basic_istream<char,std::char_traits<char>_>::read
                  ((basic_istream<char,std::char_traits<char>_> *)(param_1 + 0x20),
                   pcVar2 + *(longlong *)(param_1 + 0x138) * uVar8,*(longlong *)(param_1 + 0x138));
        uVar8 = uVar8 + 1;
LAB_1800219ff:
        uVar7 = uVar7 + 1;
      } while (uVar7 != *(ulonglong *)(param_1 + 0x140));
    }
    *(longlong *)(param_1 + 0x140) = *(longlong *)(param_1 + 0x140) - uVar9;
    plVar1 = (longlong *)(param_1 + 0x20);
    lVar4 = FUN_180034da0(param_1 + 0x38);
    if (lVar4 == 0) {
      std::basic_ios<char,std::char_traits<char>_>::setstate
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
    }
    lVar4 = FUN_180034c90(param_1 + 0x38);
    if (lVar4 == 0) {
      std::basic_ios<char,std::char_traits<char>_>::setstate
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
    }
    else {
      std::basic_ios<char,std::char_traits<char>_>::clear
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),0,false);
    }
    std::basic_ostream<char,std::char_traits<char>_>::write
              ((basic_ostream<char,std::char_traits<char>_> *)(param_1 + 0x30),pcVar2,
               *(__int64 *)(param_1 + 0x148));
    lVar4 = FUN_180034da0(param_1 + 0x38);
    if (lVar4 == 0) {
      std::basic_ios<char,std::char_traits<char>_>::setstate
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
    }
    lVar4 = FUN_180034c90(param_1 + 0x38);
    if (lVar4 == 0) {
      std::basic_ios<char,std::char_traits<char>_>::setstate
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
    }
    else {
      std::basic_ios<char,std::char_traits<char>_>::clear
                ((basic_ios<char,std::char_traits<char>_> *)
                 ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),0,false);
    }
    operator_delete__(pcVar2);
  }
  return 1;
}

