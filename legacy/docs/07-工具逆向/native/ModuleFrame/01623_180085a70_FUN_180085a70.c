
longlong FUN_180085a70(longlong param_1,type_info *param_2)

{
  bool bVar1;
  
  bVar1 = type_info::operator==
                    (param_2,(type_info *)
                             &std::
                              default_delete<struct_CFrameRuntimeInfo::FRAME_RUNTIME_RECORD_[0]>::
                              RTTI_Type_Descriptor);
  if (bVar1) {
    return param_1 + 0x18;
  }
  return 0;
}

