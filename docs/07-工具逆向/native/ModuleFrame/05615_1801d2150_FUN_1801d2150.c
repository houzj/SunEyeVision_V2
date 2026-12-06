
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801d2150(undefined8 *param_1,undefined8 param_2,longlong *param_3)

{
  char cVar1;
  undefined1 uVar2;
  undefined8 *puVar3;
  undefined1 auStack_1b8 [32];
  undefined8 local_198;
  undefined8 local_190;
  uint local_188;
  undefined1 local_180;
  undefined1 local_178;
  undefined1 local_170;
  undefined1 local_168;
  undefined1 local_160;
  undefined1 local_158;
  undefined8 local_148;
  undefined1 local_140 [24];
  undefined1 local_128 [24];
  undefined **local_110 [2];
  undefined1 local_100 [216];
  ulonglong local_28;
  
  local_148 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1b8;
  (**(code **)(*param_3 + 0x30))(param_3);
  cVar1 = *(char *)((longlong)param_1 + 0x1e);
  puVar3 = (undefined8 *)(**(code **)(*param_3 + 0xb0))(param_3,local_140);
  local_158 = *(undefined1 *)(param_1 + 3);
  local_160 = *(undefined1 *)((longlong)param_1 + 0x1d);
  local_168 = *(undefined1 *)((longlong)param_1 + 0x1c);
  local_170 = *(undefined1 *)((longlong)param_1 + 0x1b);
  local_178 = *(undefined1 *)((longlong)param_1 + 0x1a);
  local_180 = *(undefined1 *)((longlong)param_1 + 0x19);
  local_188 = (uint)(cVar1 == '\0');
  local_190 = param_1[2];
  local_198 = param_1[1];
  FUN_1801cde80(local_128,*puVar3,param_2,*param_1);
  uVar2 = FUN_1801d1f00(param_1,param_2,param_3,local_128);
  FUN_1801d7140(local_100);
  local_110[0] = google::protobuf::TextFormat::Parser::ParserImpl::ParserErrorCollector::vftable;
  FUN_1801d70f0(local_110);
  return uVar2;
}

