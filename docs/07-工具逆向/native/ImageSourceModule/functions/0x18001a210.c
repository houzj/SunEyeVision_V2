// rea decompile_all
// name: CMyAlgorithmManager::GetRootPath
// address: 0x18001a210
// body: available
// range: 0x18001a210-0x18001a3aa inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018001a29c) */
/* WARNING: Removing unreachable block (ram,0x00018001a2b9) */
/* WARNING: Type propagation algorithm not settling */
/* private: class std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class
   std::allocator<wchar_t> > __cdecl CMyAlgorithmManager::GetRootPath(void) __ptr64 */

void __thiscall CMyAlgorithmManager::GetRootPath(CMyAlgorithmManager *this)

{
  ushort uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  undefined8 *******pppppppuVar4;
  int iVar5;
  longlong *in_RDX;
  ulonglong uVar6;
  ushort *puVar7;
  ushort *puVar8;
  ushort *puVar9;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 local_80;
  ulonglong local_78 [2];
  ulonglong local_68;
  ulonglong local_60;
  undefined8 *******local_58 [2];
  ulonglong local_48;
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x1a210  24
                       ?GetRootPath@CMyAlgorithmManager@@AEAA?AV?$basic_string@_WU?$char_traits@_W@std@@V?$allocator@_W@2@@std@@XZ
                        */
  local_80 = 0xfffffffffffffffe;
  local_38 = DAT_18003c000 ^ (ulonglong)auStack_a8;
  local_88 = 0;
  FUN_18000a9e0((longlong *)local_58);
  local_60 = 7;
  local_68 = 0;
  local_78[0]._0_2_ = 0;
  FUN_180002350(local_78,L"\\Module(sp)\\x64\\Collection\\ImageSourceModule",0x2c);
  uVar2 = local_68;
  puVar9 = (ushort *)local_78;
  if (7 < local_60) {
    puVar9 = (ushort *)CONCAT62(local_78[0]._2_6_,(ushort)local_78[0]);
  }
  if (local_68 != 0) {
    if (local_68 <= local_48) {
      pppppppuVar4 = local_58;
      if (7 < local_40) {
        pppppppuVar4 = local_58[0];
      }
      puVar7 = (ushort *)((longlong)pppppppuVar4 + (local_48 - local_68) * 2);
      uVar1 = *puVar9;
      do {
        puVar3 = puVar7;
        uVar6 = uVar2;
        puVar8 = puVar9;
        if (*puVar7 == uVar1) {
          while( true ) {
            if (uVar6 == 0) goto LAB_18001a320;
            if (*puVar3 != *puVar8) break;
            puVar3 = puVar3 + 1;
            uVar6 = uVar6 - 1;
            puVar8 = puVar8 + 1;
          }
          iVar5 = 1;
          if (*puVar3 < *puVar8) {
            iVar5 = -1;
          }
          if (iVar5 == 0) {
LAB_18001a320:
            pppppppuVar4 = local_58;
            if (7 < local_40) {
              pppppppuVar4 = local_58[0];
            }
            local_48 = (longlong)puVar7 - (longlong)pppppppuVar4 >> 1;
            goto LAB_18001a339;
          }
        }
        puVar3 = (ushort *)FUN_180001c10(local_58);
        if (puVar7 == puVar3) break;
        puVar7 = puVar7 + -1;
      } while( true );
    }
    local_48 = 0xffffffffffffffff;
  }
LAB_18001a339:
  FUN_180001c30((longlong *)local_58,in_RDX,0,local_48);
  if (7 < local_60) {
    operator_delete((void *)CONCAT62(local_78[0]._2_6_,(ushort)local_78[0]));
  }
  local_60 = 7;
  local_68 = 0;
  local_78[0]._0_2_ = 0;
  if (7 < local_40) {
    operator_delete(local_58[0]);
  }
  return;
}

