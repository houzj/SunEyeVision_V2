
void FUN_1801c7120(void)

{
  undefined8 *puVar1;
  void *pvVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 in_R9;
  
  if (DAT_1802b18ed == '\0') {
    DAT_1802b18ed = '\x01';
    FUN_1801941c0(3000000,3000000,
                  "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",in_R9,
                  0xfffffffffffffffe);
    FUN_180185410(&DAT_180215550,0x14ac);
    FUN_18016a840("google/protobuf/descriptor.proto",FUN_1801c8360);
    puVar1 = operator_new(0x30);
    puVar4 = (undefined8 *)0x0;
    DAT_1802b1660 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::FileDescriptorSet::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      DAT_1802b1660 = puVar1;
    }
    pvVar2 = operator_new(0xd8);
    puVar1 = puVar4;
    if (pvVar2 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1801b5240(pvVar2);
    }
    DAT_1802b1708 = puVar1;
    pvVar2 = operator_new(0xe8);
    puVar1 = puVar4;
    if (pvVar2 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1801b4f70(pvVar2);
    }
    DAT_1802b16d0 = puVar1;
    puVar1 = operator_new(0x20);
    DAT_1802b18e0 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::DescriptorProto_ExtensionRange::vftable;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      DAT_1802b18e0 = puVar1;
    }
    puVar1 = operator_new(0x20);
    DAT_1802b1670 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::DescriptorProto_ReservedRange::vftable;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      DAT_1802b1670 = puVar1;
    }
    puVar3 = operator_new(0x58);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::FieldDescriptorProto::vftable;
      puVar3[1] = 0;
      FUN_1801c5e10(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b18d8 = puVar1;
    puVar3 = operator_new(0x28);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::OneofDescriptorProto::vftable;
      puVar3[1] = 0;
      FUN_1801c6150(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b1678 = puVar1;
    puVar3 = operator_new(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::EnumDescriptorProto::vftable;
      puVar3[1] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      puVar3[6] = 0;
      FUN_1801c5d10(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b1690 = puVar1;
    puVar3 = operator_new(0x30);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::EnumValueDescriptorProto::vftable;
      puVar3[1] = 0;
      FUN_1801c5d90(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b16b0 = puVar1;
    puVar3 = operator_new(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::ServiceDescriptorProto::vftable;
      puVar3[1] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      puVar3[6] = 0;
      FUN_1801c61d0(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b16d8 = puVar1;
    puVar3 = operator_new(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::MethodDescriptorProto::vftable;
      puVar3[1] = 0;
      FUN_1801c60b0(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b16f8 = puVar1;
    pvVar2 = operator_new(0x80);
    puVar1 = puVar4;
    if (pvVar2 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1801b52e0(pvVar2);
    }
    DAT_1802b16a8 = puVar1;
    puVar3 = operator_new(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::MessageOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined4 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    DAT_1802b16c8 = puVar1;
    pvVar2 = operator_new(0x58);
    puVar1 = puVar4;
    if (pvVar2 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1801b51e0(pvVar2);
    }
    DAT_1802b1748 = puVar1;
    puVar3 = operator_new(0x48);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::OneofOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      puVar1 = puVar3;
    }
    DAT_1802b1688 = puVar1;
    puVar3 = operator_new(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::EnumOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined2 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    DAT_1802b1698 = puVar1;
    puVar3 = operator_new(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::EnumValueOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    DAT_1802b16c0 = puVar1;
    puVar3 = operator_new(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::ServiceOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    DAT_1802b16e8 = puVar1;
    puVar3 = operator_new(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::MethodOptions::vftable;
      FUN_1801dc850(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    DAT_1802b18d0 = puVar1;
    puVar3 = operator_new(0x60);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::UninterpretedOption::vftable;
      puVar3[1] = 0;
      puVar3[3] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      FUN_1801c62d0(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b16a0 = puVar1;
    puVar3 = operator_new(0x28);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = google::protobuf::UninterpretedOption_NamePart::vftable;
      puVar3[1] = 0;
      FUN_1801c6370(puVar3);
      puVar1 = puVar3;
    }
    DAT_1802b1668 = puVar1;
    puVar1 = operator_new(0x30);
    DAT_1802b16f0 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::SourceCodeInfo::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      DAT_1802b16f0 = puVar1;
    }
    pvVar2 = operator_new(0x70);
    puVar1 = puVar4;
    if (pvVar2 != (void *)0x0) {
      puVar1 = (undefined8 *)FUN_1801b5570(pvVar2);
    }
    DAT_1802b16b8 = puVar1;
    puVar1 = operator_new(0x30);
    DAT_1802b1680 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::GeneratedCodeInfo::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      DAT_1802b1680 = puVar1;
    }
    puVar1 = operator_new(0x40);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = google::protobuf::GeneratedCodeInfo_Annotation::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      FUN_1801c6030(puVar1);
      puVar4 = puVar1;
    }
    puVar1 = DAT_1802b1708;
    DAT_1802b1700 = puVar4;
    if (DAT_1802b16a8 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar1[0x18] = DAT_1802b16a8;
    if (DAT_1802b16f0 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar1[0x19] = DAT_1802b16f0;
    puVar4 = DAT_1802b16d0;
    if (DAT_1802b16c8 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[0x16] = DAT_1802b16c8;
    puVar4 = DAT_1802b18d8;
    if (DAT_1802b1748 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[10] = DAT_1802b1748;
    puVar4 = DAT_1802b1678;
    if (DAT_1802b1688 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[4] = DAT_1802b1688;
    puVar4 = DAT_1802b1690;
    if (DAT_1802b1698 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[7] = DAT_1802b1698;
    puVar4 = DAT_1802b16b0;
    if (DAT_1802b16c0 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[4] = DAT_1802b16c0;
    puVar4 = DAT_1802b16d8;
    if (DAT_1802b16e8 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[7] = DAT_1802b16e8;
    puVar4 = DAT_1802b16f8;
    if (DAT_1802b18d0 == (undefined8 *)0x0) {
      FUN_1801c7120();
    }
    puVar4[6] = DAT_1802b18d0;
    FUN_1801940c0(FUN_1801c8700);
  }
  return;
}

