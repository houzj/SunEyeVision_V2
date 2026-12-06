
undefined8 * FUN_1801da0b0(undefined8 *param_1,uint param_2)

{
  *param_1 = google::protobuf::internal::DescriptorPoolExtensionFinder::vftable;
  FUN_1801dc890();
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

