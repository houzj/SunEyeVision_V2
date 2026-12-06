
bool FUN_180021560(longlong param_1,ulonglong param_2,char *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  uint uStack_34;
  longlong local_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  longlong local_18;
  
  if ((*(byte *)(param_1 + 0x18) & 2) == 0) {
    return false;
  }
  local_28 = *(longlong *)(param_1 + 0x138) * param_2;
  local_18 = (ulonglong)uStack_34 << 0x20;
  uStack_20 = 0;
  uStack_1c = 0;
  std::basic_ostream<char,std::char_traits<char>_>::seekp
            ((basic_ostream<char,std::char_traits<char>_> *)(param_1 + 0x30),&local_28);
  std::basic_ostream<char,std::char_traits<char>_>::write
            ((basic_ostream<char,std::char_traits<char>_> *)(param_1 + 0x30),param_3,
             *(__int64 *)(param_1 + 0x138));
  if (*(ulonglong *)(param_1 + 0x140) <= param_2) {
    *(ulonglong *)(param_1 + 0x140) = param_2 + 1;
    *(longlong *)(param_1 + 0x148) = *(longlong *)(param_1 + 0x148) + *(longlong *)(param_1 + 0x138)
    ;
  }
  plVar1 = (longlong *)(param_1 + 0x20);
  lVar2 = FUN_180034da0(param_1 + 0x38);
  if (lVar2 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
  }
  std::basic_ios<char,std::char_traits<char>_>::clear
            ((basic_ios<char,std::char_traits<char>_> *)
             ((longlong)*(int *)(*plVar1 + 4) + 0x20 + param_1),0,false);
  lVar2 = FUN_180034c90(param_1 + 0x38);
  if (lVar2 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
  }
  else {
    std::basic_ios<char,std::char_traits<char>_>::clear
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),0,false);
  }
  return *(longlong *)(param_1 + 200) != 0;
}

