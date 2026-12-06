
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18015cf10(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined4 param_4)

{
  int iVar1;
  void *_DstBuf;
  undefined8 *puVar2;
  longlong lVar3;
  wchar_t *_Filename;
  FILE *_File;
  size_t sVar4;
  undefined4 uVar5;
  undefined1 auStack_168 [32];
  undefined4 local_148;
  undefined8 local_140;
  undefined4 local_138;
  undefined8 local_130;
  undefined4 local_128;
  undefined4 local_120;
  undefined4 local_118;
  undefined4 local_110;
  undefined4 local_108;
  undefined4 local_100;
  undefined8 local_f8;
  undefined4 local_f0;
  undefined4 local_e8;
  undefined4 local_e0;
  undefined4 local_d8;
  undefined2 local_c8 [8];
  undefined8 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  void *local_90 [3];
  ulonglong local_78;
  undefined1 local_70 [40];
  ulonglong local_48;
  
  local_a8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  local_a0 = param_3;
  local_98 = param_2;
  _DstBuf = (void *)thunk_FUN_1801e90b0(0x4000,&DAT_1802b1a11);
  if (_DstBuf == (void *)0x0) {
    if (7 < (ulonglong)param_2[3]) {
      operator_delete((void *)*param_2);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (7 < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    uVar5 = 0xe0000002;
  }
  else {
    local_b0 = 7;
    local_b8 = 0;
    local_c8[0] = 0;
    FUN_18003efa0(local_c8,param_2,0,0xffffffffffffffff);
    puVar2 = (undefined8 *)FUN_1800dabb0(local_90,local_c8,1);
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    local_d8 = 1;
    local_e0 = 0x800;
    local_e8 = 0x24;
    local_f0 = 0;
    local_f8 = 0;
    local_100 = 0;
    local_108 = 8;
    local_110 = 0xfffffff1;
    local_118 = 0;
    local_128 = 8;
    local_130 = 0;
    local_138 = 0;
    local_140 = 0;
    local_148 = 0;
    local_120 = param_4;
    iVar1 = FUN_18015f030(*param_1,puVar2,local_70,0);
    if (0xf < local_78) {
      operator_delete(local_90[0]);
    }
    if (iVar1 == 0) {
      lVar3 = FUN_18003ee00(param_3);
      if (lVar3 == 0) {
        uVar5 = 0xe0000001;
      }
      else {
        _Filename = (wchar_t *)FUN_18003ee00(param_3);
        _File = _wfopen(_Filename,L"rb");
        if (_File == (FILE *)0x0) {
          uVar5 = 0x186ae;
        }
        else {
          do {
            sVar4 = fread(_DstBuf,1,0x4000,_File);
            iVar1 = ferror(_File);
            if ((iVar1 != 0) ||
               (iVar1 = FUN_18015f5c0(*param_1,_DstBuf,sVar4 & 0xffffffff), iVar1 != 0)) {
              uVar5 = 0x186ad;
              break;
            }
            iVar1 = feof(_File);
            uVar5 = 0;
          } while (iVar1 == 0);
          FUN_18015e970(*param_1);
          fclose(_File);
        }
      }
    }
    else {
      uVar5 = 0xe0000201;
    }
    operator_delete__(_DstBuf);
    if (7 < (ulonglong)param_2[3]) {
      operator_delete((void *)*param_2);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (7 < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
  }
  param_3[3] = 7;
  param_3[2] = 0;
  *(undefined2 *)param_3 = 0;
  return uVar5;
}

