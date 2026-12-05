
bool FUN_1800214a0(longlong param_1,ulonglong param_2,char *param_3)

{
  uint uStack_34;
  longlong local_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  longlong local_18;
  
  if (((*(byte *)(param_1 + 0x18) & 1) != 0) && (param_2 < *(ulonglong *)(param_1 + 0x140))) {
    local_28 = *(longlong *)(param_1 + 0x138) * param_2;
    local_18 = (ulonglong)uStack_34 << 0x20;
    uStack_20 = 0;
    uStack_1c = 0;
    std::basic_istream<char,std::char_traits<char>_>::seekg
              ((basic_istream<char,std::char_traits<char>_> *)(param_1 + 0x20),&local_28);
    std::basic_istream<char,std::char_traits<char>_>::read
              ((basic_istream<char,std::char_traits<char>_> *)(param_1 + 0x20),param_3,
               *(__int64 *)(param_1 + 0x138));
    return (*(byte *)((longlong)*(int *)(*(longlong *)(param_1 + 0x20) + 4) + 0x30 + param_1) & 6)
           == 0;
  }
  return false;
}

