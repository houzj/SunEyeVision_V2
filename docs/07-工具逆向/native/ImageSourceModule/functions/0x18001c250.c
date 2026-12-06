// rea decompile_all
// name: CMyAlgorithmManager::ConvertDataImage
// address: 0x18001c250
// body: available
// range: 0x18001c250-0x18001c699 inclusive
// range: 0x18001c6a3-0x18001c6d8 inclusive
// range: 0x18001c6ee-0x18001c7a4 inclusive
// range: 0x18001c822-0x18001c8c2 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::ConvertDataImage(int,int,int,unsigned char *
   __ptr64,int) __ptr64 */

int __thiscall
CMyAlgorithmManager::ConvertDataImage
          (CMyAlgorithmManager *this,int param_1,int param_2,int param_3,uchar *param_4,int param_5)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  char *pcVar8;
  rsize_t _DstSize;
  int iVar9;
  bool bVar10;
  undefined1 auStack_228 [32];
  CMyAlgorithmManager **local_208;
  undefined4 local_200;
  int local_1f8;
  eCHANNEL_TYPE local_1e8 [2];
  CMyAlgorithmManager *local_1e0;
  eSTEP_TYPE local_1d8 [3];
  int local_1cc;
  undefined8 local_1b0;
  uchar *local_1a8;
  undefined8 uStack_1a0;
  undefined8 local_198;
  undefined8 uStack_190;
  undefined8 local_188;
  uchar *puStack_180;
  undefined8 local_178;
  undefined8 uStack_170;
  undefined8 local_168;
  undefined8 uStack_160;
  uchar *local_158;
  undefined8 uStack_150;
  undefined8 local_148;
  undefined8 uStack_140;
  undefined8 local_138;
  uchar *puStack_130;
  undefined8 local_128;
  undefined8 uStack_120;
  undefined4 local_118;
  undefined4 uStack_114;
  undefined4 uStack_110;
  undefined4 uStack_10c;
  undefined4 local_108;
  undefined4 uStack_104;
  undefined4 uStack_100;
  undefined4 uStack_fc;
  uchar *local_f8;
  int iStack_f0;
  int iStack_ec;
  undefined8 local_e8;
  undefined8 uStack_e0;
  undefined8 local_d8;
  uchar *puStack_d0;
  int local_c8;
  int iStack_c4;
  undefined8 uStack_c0;
  undefined8 local_b8;
  undefined8 uStack_b0;
  uchar *local_a8;
  int iStack_a0;
  int iStack_9c;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  uchar *puStack_80;
  int local_78;
  int iStack_74;
  undefined8 uStack_70;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  ulonglong local_48;
  
                    /* 0x1c250  10  ?ConvertDataImage@CMyAlgorithmManager@@QEAAHHHHPEAEH@Z */
  local_1b0 = 0xfffffffffffffffe;
  local_48 = DAT_18003c000 ^ (ulonglong)auStack_228;
  local_1d8[0] = 0;
  local_1e8[0] = 0;
  local_1e0 = this;
  local_1cc = param_2;
  iVar3 = ConvertPixelType(this,param_3,local_1d8,local_1e8);
  if (iVar3 == 0) {
    if (this[0x25c84] == (CMyAlgorithmManager)0x0) {
LAB_18001c440:
      if ((*(longlong *)(this + 0x25aa8) == 0) &&
         (iVar3 = CreateImageInstance(this + 0x25aa8), iVar3 != 0)) {
        cVar2 = HSlog_ShouldLog(4);
        if (cVar2 == '\0') {
          return iVar3;
        }
        puVar6 = FUN_180001320();
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        local_200 = 0x1209;
        pcVar8 = "[%s] [ModuId:%d] [%s@%d] CreateImageInstance return [%x]";
        local_1f8 = iVar3;
        goto LAB_18001c880;
      }
      memset(&iStack_f0,0,0xa8);
      if (local_1e8[0] == 2) {
        iStack_ec = param_5 / 3;
        puStack_d0 = param_4 + iStack_ec;
        iVar4 = param_5 * 2;
        local_a8 = param_4 + ((int)(((longlong)iVar4 / 3 + ((longlong)iVar4 >> 0x3f) & 0xffffffffU)
                                   >> 0x1f) + iVar4 / 3 + (iVar4 >> 0x1f));
        local_c8 = iStack_ec;
        iStack_c4 = iStack_ec;
        iStack_a0 = iStack_ec;
        iStack_9c = iStack_ec;
      }
      else if (local_1e8[0] == 3) {
        iStack_ec = (int)(param_5 + (param_5 >> 0x1f & 3U)) >> 2;
        puStack_d0 = param_4 + iStack_ec;
        local_a8 = param_4 + ((int)(param_5 * 2 + (param_5 * 2 >> 0x1f & 3U)) >> 2);
        puStack_80 = param_4 + ((int)(param_5 * 3 + (param_5 * 3 >> 0x1f & 3U)) >> 2);
        local_c8 = iStack_ec;
        iStack_c4 = iStack_ec;
        iStack_a0 = iStack_ec;
        iStack_9c = iStack_ec;
        local_78 = iStack_ec;
        iStack_74 = iStack_ec;
      }
      else {
        iStack_ec = param_5;
      }
      local_f8 = param_4;
      uStack_1a0 = CONCAT44(iStack_ec,iStack_ec);
      local_1a8 = param_4;
      local_198 = local_e8;
      uStack_190 = uStack_e0;
      local_188 = local_d8;
      puStack_180 = puStack_d0;
      local_178 = CONCAT44(iStack_c4,local_c8);
      uStack_170 = uStack_c0;
      local_168 = local_b8;
      uStack_160 = uStack_b0;
      uStack_150 = CONCAT44(iStack_9c,iStack_a0);
      local_158 = local_a8;
      local_148 = local_98;
      uStack_140 = uStack_90;
      local_138 = local_88;
      puStack_130 = puStack_80;
      local_128 = CONCAT44(iStack_74,local_78);
      uStack_120 = uStack_70;
      local_118 = local_68;
      uStack_114 = uStack_64;
      uStack_110 = uStack_60;
      uStack_10c = uStack_5c;
      local_108 = local_58;
      uStack_104 = uStack_54;
      uStack_100 = uStack_50;
      uStack_fc = uStack_4c;
      local_208 = (CMyAlgorithmManager **)&local_1a8;
      iStack_f0 = iStack_ec;
      (**(code **)(**(longlong **)(this + 0x25aa8) + 0x40))
                (*(longlong **)(this + 0x25aa8),param_1,param_2,param_3);
      if (iVar3 != 0) {
        cVar2 = HSlog_ShouldLog(4);
        if (cVar2 == '\0') {
          return iVar3;
        }
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        local_200 = 0x1236;
        pcVar8 = "[%s] [ModuId:%d] [%s@%d] m_pImageConvertTool->InitImage return [%x]";
        goto LAB_18001c869;
      }
      plVar1 = *(longlong **)(this + 0x25aa8);
      if (local_1d8[0] == 2) {
        (**(code **)(*plVar1 + 0x78))(plVar1,0xc9);
      }
      else {
        (**(code **)(*plVar1 + 0x78))(plVar1,1);
      }
      iVar9 = 1;
      puVar6 = (undefined8 *)(**(code **)(**(longlong **)(this + 0x25aa8) + 0x28))();
      plVar1 = *(longlong **)(this + 0x25aa8);
      iVar3 = (**(code **)(*plVar1 + 0x18))(plVar1);
      iVar4 = (**(code **)(*plVar1 + 0x10))(plVar1);
      if (local_1d8[0] == 2) {
        iVar9 = 3;
      }
      *(int *)(this + 0x25a2c) = iVar3 * iVar4 * iVar9;
      *(undefined8 *)(this + 0x25a38) = *puVar6;
      uVar5 = 0x1080001;
      if (local_1d8[0] == 2) {
        uVar5 = 0x2180014;
      }
      *(undefined4 *)(this + 0x25a28) = uVar5;
      uVar5 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0x18))();
      *(undefined4 *)(this + 0x25a24) = uVar5;
      uVar5 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0x10))();
      *(undefined4 *)(this + 0x25a20) = uVar5;
      uVar7 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0xb8))
                        (*(longlong **)(this + 0x25aa8),"SharedMemName");
      *(undefined8 *)(this + 0x25a48) = uVar7;
    }
    else {
      if (param_3 == 0xc9) {
        if (local_1d8[0] != 2) goto LAB_18001c440;
      }
      else {
        if (param_3 == 1) {
          bVar10 = local_1d8[0] == 1;
        }
        else {
          if (param_3 != 200) goto LAB_18001c440;
          bVar10 = local_1d8[0] == 2;
        }
        if (!bVar10) goto LAB_18001c440;
      }
      local_1e0 = (CMyAlgorithmManager *)0x0;
      iVar3 = 1;
      if (local_1d8[0] == 2) {
        iVar3 = 3;
      }
      iVar4 = iVar3 * param_2 * param_1;
      _DstSize = (rsize_t)iVar4;
      local_200 = 1;
      local_208 = &local_1e0;
      iVar3 = (**(code **)(*(longlong *)(this + 0x10) + 8))
                        (this + 0x10,*(undefined4 *)(this + 0x24938),_DstSize,this + 0x25a38);
      if ((iVar3 != 0) || (*(void **)(this + 0x25a38) == (void *)0x0)) {
        *(undefined4 *)(this + 0x25a2c) = 0;
        return -0x1ffffffe;
      }
      *(int *)(this + 0x25a2c) = iVar4;
      *(int *)(this + 0x25a20) = param_1;
      *(int *)(this + 0x25a24) = local_1cc;
      if (param_3 == 0xc9) {
        *(undefined4 *)(this + 0x25a28) = 0x2180014;
      }
      else if (param_3 == 200) {
        *(undefined4 *)(this + 0x25a28) = 0x2180021;
      }
      else if (param_3 == 1) {
        *(undefined4 *)(this + 0x25a28) = 0x1080001;
      }
      *(CMyAlgorithmManager **)(this + 0x25a48) = local_1e0;
      memcpy_s(*(void **)(this + 0x25a38),_DstSize,param_4,_DstSize);
    }
    iVar3 = 0;
  }
  else {
    cVar2 = HSlog_ShouldLog(4);
    if (cVar2 == '\0') {
      return iVar3;
    }
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    local_200 = 0x11db;
    pcVar8 = "[%s] [ModuId:%d] [%s@%d] ConvertPixelType return [%x]";
LAB_18001c869:
    puVar6 = &DAT_18003cee0;
    local_1f8 = iVar3;
    if (0xf < DAT_18003cef8) {
      puVar6 = DAT_18003cee0;
    }
LAB_18001c880:
    iVar3 = local_1f8;
    local_208 = (CMyAlgorithmManager **)0x180030cc8;
    HSlog_LogPrint(4,pcVar8,puVar6,*(undefined4 *)(this + 0x24938));
  }
  return iVar3;
}

