
undefined8 *
FUN_18019a010(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
             undefined4 param_5,undefined4 param_6,undefined4 param_7,undefined4 param_8,
             undefined4 param_9)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  puVar1 = operator_new(0x58);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    uVar2 = FUN_18016dce0();
    lVar3 = FUN_180191c90();
    *puVar1 = google::protobuf::internal::GeneratedMessageReflection::vftable;
    puVar1[1] = param_1;
    puVar1[2] = param_2;
    puVar1[4] = param_3;
    *(undefined4 *)(puVar1 + 5) = param_4;
    *(undefined4 *)(puVar1 + 6) = param_5;
    *(undefined4 *)((longlong)puVar1 + 0x34) = param_6;
    *(undefined4 *)(puVar1 + 7) = param_8;
    *(undefined4 *)((longlong)puVar1 + 0x3c) = param_9;
    *(undefined4 *)(puVar1 + 8) = param_7;
    if (lVar3 == 0) {
      lVar3 = FUN_180191c90();
    }
    puVar1[9] = lVar3;
    puVar1[10] = uVar2;
  }
  return puVar1;
}

