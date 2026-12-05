
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801b2a70(longlong param_1,undefined8 param_2,undefined4 *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 auStack_b8 [32];
  undefined1 local_98;
  undefined1 local_88 [8];
  undefined8 local_80;
  undefined1 local_78 [16];
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  ulonglong local_30;
  
  local_80 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  cVar3 = FUN_1801b3360();
  if (cVar3 == '\0') {
    local_88[0] = 0;
    uVar4 = FUN_180193b80(&local_68,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                          ,0x5e);
    uVar4 = FUN_180193d70(uVar4,"Invalid symbol name: ");
    uVar4 = FUN_180193cb0(uVar4,param_2);
    FUN_180193ca0(local_88,uVar4);
    FUN_180193c40(&local_68);
    return 0;
  }
  plVar5 = (longlong *)FUN_1801b3780(param_1 + 0x10,param_2);
  if (plVar5 != (longlong *)**(longlong **)(param_1 + 0x10)) {
    if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
      plVar1 = (longlong *)*plVar5;
      if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
        cVar3 = *(char *)(plVar1[2] + 0x19);
        plVar2 = (longlong *)plVar1[2];
        while (plVar5 = plVar1, cVar3 == '\0') {
          cVar3 = *(char *)(plVar2[2] + 0x19);
          plVar1 = plVar2;
          plVar2 = (longlong *)plVar2[2];
        }
      }
      else {
        cVar3 = *(char *)(plVar5[1] + 0x19);
        plVar1 = (longlong *)plVar5[1];
        while ((plVar2 = plVar1, cVar3 == '\0' && (plVar5 == (longlong *)*plVar2))) {
          cVar3 = *(char *)(plVar2[1] + 0x19);
          plVar1 = (longlong *)plVar2[1];
          plVar5 = plVar2;
        }
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          plVar5 = plVar2;
        }
      }
    }
    else {
      plVar5 = (longlong *)plVar5[2];
    }
  }
  if (plVar5 == *(longlong **)(param_1 + 0x10)) {
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006470(&local_68,param_2,0,0xffffffffffffffff);
    local_48 = *param_3;
    uStack_44 = param_3[1];
    uStack_40 = param_3[2];
    uStack_3c = param_3[3];
    local_98 = DAT_1802b1659;
    FUN_1801b1c80(param_1 + 0x10,local_78,0,&local_68);
  }
  else {
    cVar3 = FUN_1801b32e0(param_1,plVar5 + 4,param_2);
    if (cVar3 != '\0') {
      local_88[0] = 0;
      uVar4 = FUN_180193b80(&local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                            ,0x6d);
      uVar4 = FUN_180193d70(uVar4,"Symbol name \"");
      uVar4 = FUN_180193cb0(uVar4,param_2);
      uVar4 = FUN_180193d70(uVar4,"\" conflicts with the existing symbol \"");
      uVar4 = FUN_180193cb0(uVar4,plVar5 + 4);
      uVar4 = FUN_180193d70(uVar4,&DAT_18020ce60);
      FUN_180193ca0(local_88,uVar4);
      FUN_180193c40(&local_68);
      return 0;
    }
    if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
      plVar1 = (longlong *)plVar5[2];
      if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
        cVar3 = *(char *)(*plVar1 + 0x19);
        plVar5 = plVar1;
        plVar1 = (longlong *)*plVar1;
        while (cVar3 == '\0') {
          cVar3 = *(char *)(*plVar1 + 0x19);
          plVar5 = plVar1;
          plVar1 = (longlong *)*plVar1;
        }
      }
      else {
        cVar3 = *(char *)(plVar5[1] + 0x19);
        plVar2 = (longlong *)plVar5[1];
        plVar1 = plVar5;
        while ((plVar5 = plVar2, cVar3 == '\0' && (plVar1 == (longlong *)plVar5[2]))) {
          cVar3 = *(char *)(plVar5[1] + 0x19);
          plVar2 = (longlong *)plVar5[1];
          plVar1 = plVar5;
        }
      }
    }
    if ((plVar5 != *(longlong **)(param_1 + 0x10)) &&
       (cVar3 = FUN_1801b32e0(param_1,param_2,plVar5 + 4), cVar3 != '\0')) {
      local_88[0] = 0;
      uVar4 = FUN_180193b80(&local_68,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                            ,0x7a);
      uVar4 = FUN_180193d70(uVar4,"Symbol name \"");
      uVar4 = FUN_180193cb0(uVar4,param_2);
      uVar4 = FUN_180193d70(uVar4,"\" conflicts with the existing symbol \"");
      uVar4 = FUN_180193cb0(uVar4,plVar5 + 4);
      uVar4 = FUN_180193d70(uVar4,&DAT_18020ce60);
      FUN_180193ca0(local_88,uVar4);
      FUN_180193c40(&local_68);
      return 0;
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006470(&local_68,param_2,0,0xffffffffffffffff);
    local_48 = *param_3;
    uStack_44 = param_3[1];
    uStack_40 = param_3[2];
    uStack_3c = param_3[3];
    local_98 = DAT_1802b1659;
    FUN_1801b1400(param_1 + 0x10,local_78,plVar5,&local_68);
  }
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  return 1;
}

