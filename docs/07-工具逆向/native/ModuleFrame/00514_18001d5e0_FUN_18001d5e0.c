
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001d5e0(FILE *param_1,undefined8 param_2,undefined8 param_3,undefined8 *param_4,
                  undefined8 *param_5)

{
  undefined8 uVar1;
  undefined1 auStack_2d8 [32];
  undefined8 local_2b8;
  undefined8 local_2a8;
  undefined4 *puStack_2a0;
  undefined8 local_298;
  undefined8 uStack_290;
  undefined4 local_288;
  undefined4 uStack_284;
  undefined4 *puStack_280;
  undefined8 local_278;
  undefined4 local_270;
  undefined4 uStack_26c;
  undefined4 uStack_268;
  undefined4 uStack_264;
  undefined8 *local_260;
  undefined8 uStack_258;
  undefined8 *local_250;
  undefined8 uStack_248;
  undefined **local_238;
  undefined1 *local_230;
  size_t local_228;
  undefined8 local_220;
  undefined1 local_218 [512];
  ulonglong local_18;
  
  local_278 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  local_298._0_4_ = (undefined4)param_3;
  local_298._4_4_ = (undefined4)((ulonglong)param_3 >> 0x20);
  local_260 = param_4;
  if (0xf < (ulonglong)param_4[3]) {
    local_260 = (undefined8 *)*param_4;
  }
  uStack_258 = param_4[2];
  local_250 = param_5;
  if (0xf < (ulonglong)param_5[3]) {
    local_250 = (undefined8 *)*param_5;
  }
  uStack_248 = param_5[2];
  local_270 = (undefined4)local_298;
  uStack_26c = local_298._4_4_;
  uStack_268 = (undefined4)uStack_290;
  uStack_264 = uStack_290._4_4_;
  local_2a8 = DAT_1802a66e0;
  uVar1 = local_2a8;
  puStack_2a0 = &local_270;
  local_228 = 0;
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  local_230 = local_218;
  local_220 = 500;
  local_2a8._0_4_ = (undefined4)DAT_1802a66e0;
  local_2a8._4_4_ = (undefined4)((ulonglong)DAT_1802a66e0 >> 0x20);
  local_288 = (undefined4)local_2a8;
  uStack_284 = local_2a8._4_4_;
  local_298 = "[*** LOG ERROR ***] [{}] [{}] {}\n";
  uStack_290 = 0x21;
  local_2b8 = 0;
  local_2a8 = uVar1;
  puStack_280 = puStack_2a0;
  FUN_18001d550(&local_2a8,&local_238,&local_298,&local_288);
  fwrite(local_230,1,local_228,param_1);
  local_238 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if (local_230 != local_218) {
    operator_delete(local_230);
  }
  return;
}

