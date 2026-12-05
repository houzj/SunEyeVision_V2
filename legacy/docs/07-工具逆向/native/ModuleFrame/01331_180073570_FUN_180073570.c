
longlong FUN_180073570(longlong param_1,type_info *param_2)

{
  bool bVar1;
  
  bVar1 = type_info::operator==
                    (param_2,(type_info *)&std::default_delete<char_[0]>::RTTI_Type_Descriptor);
  if (bVar1) {
    return param_1 + 0x18;
  }
  return 0;
}

