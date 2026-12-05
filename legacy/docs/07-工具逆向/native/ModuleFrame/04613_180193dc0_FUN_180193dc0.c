
exception * FUN_180193dc0(exception *param_1,uint param_2)

{
  *(undefined ***)param_1 = google::protobuf::FatalException::vftable;
  if (0xf < *(ulonglong *)(param_1 + 0x40)) {
    operator_delete(*(void **)(param_1 + 0x28));
  }
  *(undefined8 *)(param_1 + 0x40) = 0xf;
  *(undefined8 *)(param_1 + 0x38) = 0;
  param_1[0x28] = (exception)0x0;
  std::exception::~exception(param_1);
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

