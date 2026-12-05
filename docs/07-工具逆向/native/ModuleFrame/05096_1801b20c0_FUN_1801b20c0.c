
void FUN_1801b20c0(undefined8 *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined1 local_res8 [8];
  
  iVar1 = 0;
  *param_1 = google::protobuf::EncodedDescriptorDatabase::vftable;
  if ((longlong)(param_1[8] - param_1[7]) >> 3 != 0) {
    lVar2 = 0;
    do {
      operator_delete(*(void **)(lVar2 + param_1[7]));
      iVar1 = iVar1 + 1;
      lVar2 = lVar2 + 8;
    } while ((ulonglong)(longlong)iVar1 < (ulonglong)((longlong)(param_1[8] - param_1[7]) >> 3));
  }
  if ((void *)param_1[7] != (void *)0x0) {
    operator_delete((void *)param_1[7]);
    param_1[7] = 0;
    param_1[8] = 0;
    param_1[9] = 0;
  }
  FUN_1801910a0(param_1 + 5,local_res8,*(undefined8 *)param_1[5],(undefined8 *)param_1[5]);
  operator_delete((void *)param_1[5]);
  FUN_1801910a0(param_1 + 3,local_res8,*(undefined8 *)param_1[3],(undefined8 *)param_1[3]);
  operator_delete((void *)param_1[3]);
  FUN_1801910a0(param_1 + 1,local_res8,*(undefined8 *)param_1[1],(undefined8 *)param_1[1]);
  operator_delete((void *)param_1[1]);
  *param_1 = google::protobuf::DescriptorDatabase::vftable;
  return;
}

