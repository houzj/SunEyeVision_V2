
void FUN_180193be0(exception *param_1)

{
  *(undefined ***)param_1 = google::protobuf::FatalException::vftable;
  if (0xf < *(ulonglong *)(param_1 + 0x40)) {
    operator_delete(*(void **)(param_1 + 0x28));
  }
  *(undefined8 *)(param_1 + 0x40) = 0xf;
  *(undefined8 *)(param_1 + 0x38) = 0;
  param_1[0x28] = (exception)0x0;
                    /* WARNING: Could not recover jumptable at 0x000180193c1f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  std::exception::~exception(param_1);
  return;
}

