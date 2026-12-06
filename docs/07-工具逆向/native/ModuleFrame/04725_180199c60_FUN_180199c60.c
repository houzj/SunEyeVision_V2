
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180199c60(longlong param_1,longlong param_2,longlong param_3,int param_4,int param_5,
                      longlong param_6)

{
  undefined4 uVar1;
  int iVar2;
  undefined1 uVar3;
  char cVar4;
  undefined8 uVar5;
  uint uVar6;
  bool bVar7;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined1 local_78 [4];
  uint local_74;
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar6 = 0;
  local_74 = 0;
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"\"MutableRawRepeatedField\"",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != param_4) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"MutableRawRepeatedField",param_4);
  }
  if (-1 < param_5) {
    bVar7 = *(int *)(*(longlong *)(param_3 + 0x78) + 0x30) != param_5;
    if (bVar7) {
      local_78[0] = 0;
      uVar5 = FUN_180193b80(local_68,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x6ba);
      local_74 = 1;
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (field->options().ctype()) == (ctype): ");
      uVar5 = FUN_180193d70(uVar5,"subtype mismatch");
      FUN_180193ca0(local_78,uVar5);
    }
    uVar6 = (uint)bVar7;
    if (bVar7) {
      uVar6 = 0;
      FUN_180193c40(local_68);
    }
  }
  if (param_6 != 0) {
    if (*(longlong *)(param_3 + 0x68) != param_6) {
      local_78[0] = 0;
      uVar5 = FUN_180193b80(local_68,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x6bc);
      uVar6 = uVar6 | 2;
      local_74 = uVar6;
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (field->message_type()) == (desc): ");
      uVar5 = FUN_180193d70(uVar5,"wrong submessage type");
      FUN_180193ca0(local_78,uVar5);
    }
    if ((uVar6 & 2) != 0) {
      FUN_180193c40(local_68);
    }
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    cVar4 = FUN_180191e60(param_3);
    if (cVar4 == '\0') {
      if (*(char *)(param_3 + 0x44) == '\0') {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
      }
      else if (*(longlong *)(param_3 + 0x60) == 0) {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
      }
      else {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
      }
      param_2 = *(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_3 / 0x90) * 4) +
                param_2;
    }
    else {
      if (*(char *)(param_3 + 0x44) == '\0') {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
      }
      else if (*(longlong *)(param_3 + 0x60) == 0) {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
      }
      else {
        param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
      }
      param_2 = FUN_1801ab400(*(int *)(*(longlong *)(param_1 + 0x20) +
                                      (longlong)(int)(param_3 / 0x90) * 4) + param_2);
    }
  }
  else {
    uVar6 = *(uint *)(param_3 + 0x3c);
    uVar1 = *(undefined4 *)(param_3 + 0x38);
    iVar2 = *(int *)(param_1 + 0x34);
    uVar3 = FUN_180191e80();
    local_88 = param_3;
    param_2 = FUN_1801df910(iVar2 + param_2,uVar1,uVar6 & 0xff,uVar3);
  }
  return param_2;
}

