
void FUN_180005a20(longlong param_1,longlong param_2)

{
  longlong lVar1;
  
  if (param_2 == param_1) {
    FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",0xa96);
  }
  lVar1 = __RTDynamicCast(param_2,0,&google::protobuf::Message::RTTI_Type_Descriptor,
                          &framework::SingleRunParamBinding::RTTI_Type_Descriptor,0);
  if (lVar1 == 0) {
    FUN_1801a3460(param_2,param_1);
    return;
  }
  FUN_180005aa0(param_1,lVar1);
  return;
}

