
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180188570(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  ulonglong extraout_RAX;
  ulonglong extraout_RAX_00;
  ulonglong extraout_RAX_01;
  ulonglong extraout_RAX_02;
  ulonglong extraout_RAX_03;
  ulonglong extraout_RAX_04;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  uint uVar8;
  undefined1 auStack_1d8 [32];
  undefined8 local_1b8;
  undefined1 local_1a8 [4];
  uint local_1a4;
  undefined **local_1a0;
  undefined8 local_198;
  undefined ***local_190;
  undefined ***local_188;
  undefined8 local_170;
  undefined8 *local_168;
  undefined1 local_160;
  undefined7 uStack_15f;
  ulonglong local_150;
  ulonglong local_148;
  undefined1 local_140;
  undefined7 uStack_13f;
  undefined8 local_130;
  ulonglong local_128;
  undefined **local_120;
  undefined1 local_118;
  undefined7 uStack_117;
  undefined8 local_108;
  ulonglong local_100;
  undefined1 local_f8;
  undefined7 uStack_f7;
  undefined8 local_e8;
  ulonglong local_e0;
  void *local_c0 [3];
  ulonglong local_a8;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_170 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  uVar8 = 0;
  local_1a4 = 0;
  if ((*(uint *)(param_1[2] + 0x10) >> 6 & 1) == 0) {
    uVar2 = FUN_18016e4c0(local_c0,"Option \"",param_2[1]);
    uVar2 = FUN_18001f730(&local_f8,uVar2,
                          "\" is a message. To set the entire message, use syntax like \"");
    uVar2 = FUN_18016e480(&local_140,uVar2,*param_2);
    uVar2 = FUN_18001f730(&local_68,uVar2,
                          " = { <proto text format> }\". To set fields within it, use syntax like \""
                         );
    uVar2 = FUN_18016e480(&local_88,uVar2,*param_2);
    local_1b8 = FUN_18001f730(&local_160,uVar2,".foo = value\".");
    uVar3 = FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
    if (0xf < local_148) {
      operator_delete((void *)CONCAT71(uStack_15f,local_160));
      uVar3 = extraout_RAX;
    }
    local_148 = 0xf;
    local_150 = 0;
    local_160 = 0;
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
      uVar3 = extraout_RAX_00;
    }
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
      uVar3 = extraout_RAX_01;
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    if (0xf < local_128) {
      operator_delete((void *)CONCAT71(uStack_13f,local_140));
      uVar3 = extraout_RAX_02;
    }
    local_128 = 0xf;
    local_130 = 0;
    local_140 = 0;
    if (0xf < local_e0) {
      operator_delete((void *)CONCAT71(uStack_f7,local_f8));
      uVar3 = extraout_RAX_03;
    }
    local_e0 = 0xf;
    local_e8 = 0;
    local_f8 = 0;
    if (0xf < local_a8) {
      operator_delete(local_c0[0]);
      uVar3 = extraout_RAX_04;
    }
    uVar3 = uVar3 & 0xffffffffffffff00;
  }
  else {
    plVar4 = (longlong *)(**(code **)(param_1[3] + 8))(param_1 + 3,param_2[0xd]);
    puVar5 = (undefined8 *)(**(code **)(*plVar4 + 0x18))(plVar4);
    local_168 = puVar5;
    if (puVar5 == (undefined8 *)0x0) {
      local_1a8[0] = 0;
      uVar2 = FUN_180181600(param_2,local_c0);
      local_1a4 = 1;
      uVar6 = FUN_180193b80(&local_f8,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                            0x1808);
      uVar8 = 3;
      local_1a4 = 3;
      uVar6 = FUN_180193d70(uVar6,"CHECK failed: dynamic.get() != NULL: ");
      uVar6 = FUN_180193d70(uVar6,"Could not create an instance of ");
      uVar2 = FUN_180193cb0(uVar6,uVar2);
      FUN_180193ca0(local_1a8,uVar2);
    }
    if ((uVar8 & 2) != 0) {
      uVar8 = uVar8 & 0xfffffffd;
      local_1a4 = uVar8;
      FUN_180193c40(&local_f8);
    }
    if (((uVar8 & 1) != 0) && (uVar8 = uVar8 & 0xfffffffe, 0xf < local_a8)) {
      operator_delete(local_c0[0]);
    }
    local_120 = google::protobuf::_anon_867D2469::AggregateErrorCollector::vftable;
    local_100 = 0xf;
    local_108 = 0;
    local_118 = 0;
    local_1a0 = google::protobuf::DescriptorBuilder::OptionInterpreter::AggregateOptionFinder::
                vftable;
    local_198 = *param_1;
    FUN_1801cde60(&local_190);
    local_190 = &local_120;
    local_188 = &local_1a0;
    cVar1 = FUN_1801d2280(&local_190,*(undefined8 *)(param_1[2] + 0x58),puVar5);
    if (cVar1 == '\0') {
      uVar2 = FUN_18016e4c0(local_c0,"Error while parsing option value for \"",*param_2);
      uVar2 = FUN_18001f730(&local_140,uVar2,&DAT_18020ea14);
      local_1b8 = FUN_18016e480(&local_f8,uVar2,&local_118);
      FUN_180176450(*param_1,param_1[1] + 0x20,param_1[2],8);
      if (0xf < local_e0) {
        operator_delete((void *)CONCAT71(uStack_f7,local_f8));
      }
      local_e0 = 0xf;
      local_e8 = 0;
      local_f8 = 0;
      if (0xf < local_128) {
        operator_delete((void *)CONCAT71(uStack_13f,local_140));
      }
      local_128 = 0xf;
      local_130 = 0;
      local_140 = 0;
      if (0xf < local_a8) {
        operator_delete(local_c0[0]);
      }
      uVar3 = 0;
    }
    else {
      local_148 = 0xf;
      local_150 = 0;
      local_160 = 0;
      FUN_1801a4950(puVar5,&local_160);
      if (*(int *)((longlong)param_2 + 0x3c) == 0xb) {
        uVar2 = FUN_1801a4f10(param_3,*(undefined4 *)(param_2 + 7));
        FUN_180006470(uVar2,&local_160,0,0xffffffffffffffff);
      }
      else {
        if (*(int *)((longlong)param_2 + 0x3c) != 10) {
          local_1a8[0] = 0;
          uVar2 = FUN_180193b80(local_c0,3,
                                "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                ,0x181c);
          uVar8 = uVar8 | 4;
          local_1a4 = uVar8;
          uVar2 = FUN_180193d70(uVar2,
                                "CHECK failed: (option_field->type()) == (FieldDescriptor::TYPE_GROUP): "
                               );
          FUN_180193ca0(local_1a8,uVar2);
        }
        if ((uVar8 & 4) != 0) {
          FUN_180193c40(local_c0);
        }
        uVar2 = FUN_1801a4e10(param_3,*(undefined4 *)(param_2 + 7));
        puVar7 = &local_160;
        if (0xf < local_148) {
          puVar7 = (undefined1 *)CONCAT71(uStack_15f,local_160);
        }
        FUN_1801a5700(uVar2,puVar7,local_150 & 0xffffffff);
      }
      uVar3 = 1;
      if (0xf < local_148) {
        operator_delete((void *)CONCAT71(uStack_15f,local_160));
      }
      local_148 = 0xf;
      local_150 = 0;
      local_160 = 0;
    }
    FUN_180169de0(&local_190);
    FUN_1801ce060(&local_1a0);
    if (0xf < local_100) {
      operator_delete((void *)CONCAT71(uStack_117,local_118));
    }
    local_100 = 0xf;
    local_108 = 0;
    local_118 = 0;
    FUN_1801d70f0(&local_120);
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  return uVar3;
}

