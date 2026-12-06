// rea decompile_all
// name: CMyAlgorithmManager::ConvertFileImage
// address: 0x18001c8d0
// body: available
// range: 0x18001c8d0-0x18001cb2f inclusive
// range: 0x18001d091-0x18001d0ba inclusive
// range: 0x18001d0de-0x18001d19b inclusive
// range: 0x18001d1b9-0x18001d241 inclusive
// range: 0x18001d2b9-0x18001d2ee inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018001d234) */
/* WARNING: Removing unreachable block (ram,0x00018001d1b9) */
/* WARNING: Removing unreachable block (ram,0x00018001d1c8) */
/* WARNING: Removing unreachable block (ram,0x00018001d1d2) */
/* WARNING: Removing unreachable block (ram,0x00018001d1ed) */
/* WARNING: Removing unreachable block (ram,0x00018001d1f5) */
/* WARNING: Removing unreachable block (ram,0x00018001d1fd) */
/* public: int __cdecl CMyAlgorithmManager::ConvertFileImage(int,int,int,char const * __ptr64)
   __ptr64 */

int __thiscall
CMyAlgorithmManager::ConvertFileImage
          (CMyAlgorithmManager *this,int param_1,int param_2,int param_3,char *param_4)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  _MVD_PIXEL_FORMAT_ _Var4;
  int iVar5;
  int iVar6;
  undefined4 uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  int iVar10;
  undefined1 auStack_268 [32];
  char *local_248;
  undefined4 local_240;
  int local_238;
  CMyAlgorithmManager *local_220;
  eSTEP_TYPE local_218 [2];
  undefined8 local_210;
  eCHANNEL_TYPE local_208 [2];
  int local_200;
  int local_1f8;
  int local_1d8;
  char *local_1b8;
  undefined8 local_1b0;
  ulonglong local_48;
  
                    /* 0x1c8d0  11  ?ConvertFileImage@CMyAlgorithmManager@@QEAAHHHHPEBD@Z */
  local_1b0 = 0xfffffffffffffffe;
  local_48 = DAT_18003c000 ^ (ulonglong)auStack_268;
  local_1b8 = param_4;
  local_218[0] = 0;
  local_208[0] = 0;
  local_220 = this;
  local_200 = param_3;
  local_1f8 = param_2;
  local_1d8 = param_1;
  iVar3 = ConvertPixelType(this,param_3,local_218,local_208);
  if ((iVar3 != 0) && (cVar2 = HSlog_ShouldLog(4), cVar2 != '\0')) {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar8 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar8 = DAT_18003cee0;
    }
    local_240 = 0x127a;
    local_248 = "CMyAlgorithmManager::ConvertFileImage";
    local_238 = iVar3;
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ConvertPixelType return [%x]",puVar8,
                   *(undefined4 *)(this + 0x24938));
  }
  if ((*(longlong *)(this + 0x25aa8) == 0) &&
     (iVar3 = CreateImageInstance(this + 0x25aa8), iVar3 != 0)) {
    cVar2 = HSlog_ShouldLog(4);
    if (cVar2 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar8 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar8 = DAT_18003cee0;
      }
      local_240 = 0x1283;
      local_248 = "CMyAlgorithmManager::ConvertFileImage";
      local_238 = iVar3;
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CreateImageInstance return [%x]",puVar8,
                     *(undefined4 *)(this + 0x24938));
    }
  }
  else {
    local_210 = 0;
    (**(code **)(**(longlong **)(this + 0x25aa8) + 0x38))(*(longlong **)(this + 0x25aa8),param_4,0);
    _Var4 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0x20))();
    iVar3 = ConvertPixelType(this,_Var4,local_218,local_208);
    if (iVar3 == 0) {
      plVar1 = *(longlong **)(this + 0x25aa8);
      if (local_218[0] == 2) {
        (**(code **)(*plVar1 + 0x78))(plVar1,0xc9);
      }
      else {
        (**(code **)(*plVar1 + 0x78))(plVar1,1);
      }
      puVar8 = (undefined8 *)(**(code **)(**(longlong **)(this + 0x25aa8) + 0x28))();
      plVar1 = *(longlong **)(this + 0x25aa8);
      iVar5 = (**(code **)(*plVar1 + 0x18))(plVar1);
      iVar6 = (**(code **)(*plVar1 + 0x10))(plVar1);
      iVar10 = 1;
      if (local_218[0] == 2) {
        iVar10 = 3;
      }
      *(int *)(this + 0x25a2c) = iVar5 * iVar6 * iVar10;
      *(undefined8 *)(this + 0x25a38) = *puVar8;
      uVar7 = 0x1080001;
      if (local_218[0] == 2) {
        uVar7 = 0x2180014;
      }
      *(undefined4 *)(this + 0x25a28) = uVar7;
      uVar7 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0x18))();
      *(undefined4 *)(this + 0x25a24) = uVar7;
      uVar7 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0x10))();
      *(undefined4 *)(this + 0x25a20) = uVar7;
      uVar9 = (**(code **)(**(longlong **)(this + 0x25aa8) + 0xb8))
                        (*(longlong **)(this + 0x25aa8),"SharedMemName");
      *(undefined8 *)(this + 0x25a48) = uVar9;
    }
    else {
      cVar2 = HSlog_ShouldLog(4);
      if (cVar2 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar8 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar8 = DAT_18003cee0;
        }
        local_240 = 0x1295;
        local_248 = "CMyAlgorithmManager::ConvertFileImage";
        local_238 = iVar3;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ConvertPixelType return [%x]",puVar8,
                       *(undefined4 *)(this + 0x24938));
      }
    }
  }
  return iVar3;
}

