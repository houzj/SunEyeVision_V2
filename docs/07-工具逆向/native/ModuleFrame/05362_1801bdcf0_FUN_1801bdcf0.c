
void FUN_1801bdcf0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x3b4e);
  }
  lVar1 = __RTDynamicCast(param_2,0,&google::protobuf::Message::RTTI_Type_Descriptor,
                          &google::protobuf::GeneratedCodeInfo_Annotation::RTTI_Type_Descriptor,0);
  if (lVar1 == 0) {
    FUN_1801a3460(param_2,param_1);
    return;
  }
  FUN_1801bdc30(param_1,lVar1);
  return;
}

