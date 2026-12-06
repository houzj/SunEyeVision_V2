
undefined8 * FUN_1801c3a10(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = operator_new(0x20);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = google::protobuf::DescriptorProto_ExtensionRange::vftable;
    puVar1[1] = 0;
    *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
    *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
  }
  if (param_2 != 0) {
    FUN_1801b4a30(param_2,puVar1);
  }
  return puVar1;
}

