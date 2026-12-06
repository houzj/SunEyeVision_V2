
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801941c0(int param_1,int param_2,char *param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_e8 [32];
  undefined8 local_c8;
  undefined4 local_c0 [2];
  char *local_b8;
  undefined4 local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_c8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  lVar4 = -1;
  if (3000000 < param_2) {
    uVar2 = FUN_1801944d0(local_68,3000000);
    uVar3 = FUN_1801944d0(&local_88,param_2);
    local_c0[0] = 3;
    local_b8 = "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\stubs\\common.cc";
    local_b0 = 0x43;
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_18001f5e0(&local_a8,"This program requires version ",0x1e);
    FUN_18001f7a0(&local_a8,uVar3,0,0xffffffffffffffff);
    FUN_18001f5e0(&local_a8," of the Protocol Buffer runtime library, but the installed version is "
                  ,0x46);
    FUN_18001f7a0(&local_a8,uVar2,0,0xffffffffffffffff);
    FUN_18001f5e0(&local_a8,
                  ".  Please update your library.  If you compiled the program yourself, make sure that your headers are from the same version of Protocol Buffers as your link-time library.  (Version verification failed in \""
                  ,0xcd);
    lVar5 = 0;
    if (*param_3 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_3[lVar5] != '\0');
    }
    FUN_18001f5e0(&local_a8,param_3,lVar5);
    FUN_18001f5e0(&local_a8,&DAT_18020ef70,3);
    FUN_180193e70(local_c0);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  if (param_1 < 3000000) {
    uVar2 = FUN_1801944d0(local_68,3000000);
    uVar3 = FUN_1801944d0(&local_88,param_1);
    local_c0[0] = 3;
    local_b8 = "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\stubs\\common.cc";
    local_b0 = 0x4e;
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_18001f5e0(&local_a8,"This program was compiled against version ",0x2a);
    FUN_18001f7a0(&local_a8,uVar3,0,0xffffffffffffffff);
    FUN_18001f5e0(&local_a8,
                  " of the Protocol Buffer runtime library, which is not compatible with the installed version ("
                  ,0x5d);
    FUN_18001f7a0(&local_a8,uVar2,0,0xffffffffffffffff);
    FUN_18001f5e0(&local_a8,
                  ").  Contact the program author for an update.  If you compiled the program yourself, make sure that your headers are from the same version of Protocol Buffers as your link-time library.  (Version verification failed in \""
                  ,0xdc);
    cVar1 = *param_3;
    lVar5 = 0;
    while (cVar1 != '\0') {
      lVar4 = lVar4 + 1;
      lVar5 = lVar4;
      cVar1 = param_3[lVar4];
    }
    FUN_18001f5e0(&local_a8,param_3,lVar5);
    FUN_18001f5e0(&local_a8,&DAT_18020ef70,3);
    FUN_180193e70(local_c0);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return;
}

