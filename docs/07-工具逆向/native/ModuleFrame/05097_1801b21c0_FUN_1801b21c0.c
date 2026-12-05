
undefined8 * FUN_1801b21c0(undefined8 *param_1,byte param_2)

{
  *param_1 = google::protobuf::DescriptorDatabase::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

