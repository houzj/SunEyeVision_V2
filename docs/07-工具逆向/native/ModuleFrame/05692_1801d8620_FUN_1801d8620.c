
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_1801d8620(char *param_1)

{
  char *pcVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  char *pcVar4;
  uint uVar5;
  undefined4 uVar6;
  undefined1 auStack_b8 [32];
  undefined1 local_98 [4];
  uint local_94;
  char *local_90;
  undefined8 local_88;
  void *local_80 [3];
  ulonglong local_68;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_88 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar5 = 0;
  local_94 = 0;
  pcVar4 = param_1;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    pcVar4 = *(char **)param_1;
  }
  uVar6 = FUN_1801d67e0(pcVar4,&local_90);
  pcVar1 = local_90;
  if (((*local_90 + 0xbbU & 0xdf) == 0) &&
     (pcVar1 = local_90 + 1, (local_90[1] - 0x2bU & 0xfd) == 0)) {
    pcVar1 = local_90 + 2;
  }
  local_90 = pcVar1;
  if ((*local_90 + 0xbaU & 0xdf) == 0) {
    local_90 = local_90 + 1;
  }
  if (((longlong)local_90 - (longlong)pcVar4 != *(longlong *)(param_1 + 0x10)) || (*pcVar4 == '-'))
  {
    local_98[0] = 0;
    uVar2 = FUN_1801af090(local_80,param_1);
    local_94 = 1;
    uVar3 = FUN_180193b80(local_60,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\tokenizer.cc",
                          0x397);
    uVar5 = 3;
    local_94 = 3;
    uVar3 = FUN_180193d70(uVar3,
                          " Tokenizer::ParseFloat() passed text that could not have been tokenized as a float: "
                         );
    uVar2 = FUN_180193cb0(uVar3,uVar2);
    FUN_180193ca0(local_98,uVar2);
  }
  if ((uVar5 & 2) != 0) {
    uVar5 = uVar5 & 0xfffffffd;
    local_94 = uVar5;
    FUN_180193c40(local_60);
  }
  if (((uVar5 & 1) != 0) && (0xf < local_68)) {
    operator_delete(local_80[0]);
  }
  return uVar6;
}

