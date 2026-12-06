
void FUN_1801aaaf0(longlong *param_1)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  void *local_res8;
  undefined8 *local_res10;
  undefined8 *local_res18;
  undefined1 local_res20 [8];
  
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    lVar1 = *param_1;
    if (lVar1 == 0) {
      local_res8 = operator_new(0x30);
      if (local_res8 == (void *)0x0) {
        lVar4 = 0;
      }
      else {
        lVar4 = FUN_1801a8170(local_res8,0,0,0);
      }
    }
    else {
      local_res8 = (void *)FUN_1801a49f0(lVar1,&google::protobuf::
                                                Map<google::protobuf::MapKey,google::protobuf::MapValueRef>
                                                ::InnerMap::RTTI_Type_Descriptor,0x30);
      local_res10 = local_res8;
      if (local_res8 == (void *)0x0) {
        lVar4 = 0;
      }
      else {
        lVar4 = FUN_1801a8170(local_res8,0,0,lVar1);
      }
      FUN_1801a4990(lVar1,lVar4,FUN_1801a8050);
    }
    param_1[2] = lVar4;
  }
  else {
    lVar1 = *param_1;
    if (lVar1 == 0) {
      puVar2 = operator_new(0x50);
      puVar5 = (undefined8 *)0x0;
      if (puVar2 != (undefined8 *)0x0) {
        *puVar2 = 0;
        puVar2[1] = 0;
        puVar2[2] = 0;
        local_res10 = puVar2;
        uVar3 = FUN_1801acdc0(puVar2,0,0);
        *puVar2 = uVar3;
        puVar5 = puVar2 + 3;
        *puVar5 = 0;
        puVar2[4] = 0;
        puVar2[5] = 0;
        puVar2[6] = 0;
        *(undefined4 *)(puVar2 + 9) = 0x3f800000;
        local_res8 = (void *)*puVar2;
        puVar2[4] = *puVar5;
        FUN_1801ad050(puVar5,&local_res18,*puVar5,0x10,&local_res8);
        puVar2[7] = 7;
        puVar2[8] = 8;
        FUN_1801ae710(puVar2,0);
        puVar5 = puVar2;
      }
    }
    else {
      puVar2 = (undefined8 *)
               FUN_1801a49f0(lVar1,&google::protobuf::
                                    hash_map<google::protobuf::MapKey,google::protobuf::MapPair<google::protobuf::MapKey,google::protobuf::MapValueRef>*___ptr64,google::protobuf::hash<google::protobuf::MapKey>,std::equal_to<google::protobuf::MapKey>,google::protobuf::Map<google::protobuf::MapKey,google::protobuf::MapValueRef>::MapAllocator<std::pair<google::protobuf::MapKey_const_,google::protobuf::MapPair<google::protobuf::MapKey,google::protobuf::MapValueRef>*___ptr64>_>_>
                                    ::RTTI_Type_Descriptor,0x50);
      puVar5 = (undefined8 *)0x0;
      local_res10 = puVar2;
      local_res18 = puVar2;
      if (puVar2 != (undefined8 *)0x0) {
        *puVar2 = 0;
        puVar2[1] = 0;
        puVar2[2] = lVar1;
        uVar3 = FUN_1801acdc0(puVar2,0,0);
        *puVar2 = uVar3;
        puVar5 = puVar2 + 3;
        *puVar5 = 0;
        puVar2[4] = 0;
        puVar2[5] = 0;
        puVar2[6] = lVar1;
        *(undefined4 *)(puVar2 + 9) = 0x3f800000;
        local_res8 = (void *)*puVar2;
        puVar2[4] = *puVar5;
        FUN_1801ad050(puVar5,local_res20,*puVar5,0x10,&local_res8);
        puVar2[7] = 7;
        puVar2[8] = 8;
        FUN_1801ae710(puVar2,0);
        puVar5 = puVar2;
      }
      FUN_1801a4990(lVar1,puVar5,FUN_1801a8300);
    }
    param_1[2] = (longlong)puVar5;
  }
  return;
}

