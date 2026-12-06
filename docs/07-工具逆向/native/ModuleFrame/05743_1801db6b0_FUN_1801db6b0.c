
undefined1
FUN_1801db6b0(undefined8 param_1,undefined4 param_2,longlong param_3,longlong *param_4,
             undefined8 param_5)

{
  undefined1 uVar1;
  undefined8 *puVar2;
  undefined ***pppuVar3;
  undefined **local_50;
  longlong *local_48;
  undefined **local_40;
  undefined8 local_38;
  undefined **local_30;
  undefined8 local_28;
  undefined8 local_20;
  undefined8 local_18;
  
  local_40 = google::protobuf::internal::UnknownFieldSetFieldSkipper::vftable;
  local_38 = param_5;
  if (*(longlong *)(param_3 + 0x40) == 0) {
    local_50 = google::protobuf::internal::GeneratedExtensionFinder::vftable;
    local_48 = param_4;
    uVar1 = FUN_1801dfd70();
    local_50 = google::protobuf::internal::GeneratedExtensionFinder::vftable;
    pppuVar3 = &local_50;
  }
  else {
    puVar2 = (undefined8 *)(**(code **)(*param_4 + 0xb0))(param_4,&local_50);
    local_18 = *puVar2;
    local_20 = *(undefined8 *)(param_3 + 0x48);
    local_28 = *(undefined8 *)(param_3 + 0x40);
    local_30 = google::protobuf::internal::DescriptorPoolExtensionFinder::vftable;
    uVar1 = FUN_1801dfd70(param_1,param_2,param_3,&local_30,&local_40);
    local_30 = google::protobuf::internal::DescriptorPoolExtensionFinder::vftable;
    pppuVar3 = &local_30;
  }
  FUN_1801dc890(pppuVar3);
  return uVar1;
}

